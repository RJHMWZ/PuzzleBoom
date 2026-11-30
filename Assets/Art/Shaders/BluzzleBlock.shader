Shader "Bluzzle/Block"
{
    Properties
    {
        _BaseMap("Shadow alpha", 2D)="white"{}
        _BaseColor("Shadow tint", Color)=(1,1,1,1)
        _Cutoff("Shadow cutoff", Float)=0
        _Cull("Cull", Float)=2
        _Tint("Paint", Color)=(1,1,1,1)
        _Ambient("Ambient", Range(0,1))=0.55
        _Band("Gloss offset / width", Vector)=(0.13,0.16,0,0)
        _Sky("Reflected sky", Color)=(0.35,0.4,0.65,1)
        _Ground("Reflected floor", Color)=(0.1,0.1,0.25,1)
        _Gloss("Gloss", Range(0,1))=0.2
        _Rim("Rim", Range(0,1))=0.15
        _Glint("Sweep position / half width / strength", Vector)=(0,0.3,0,0)
        _Emission("Emission", Float)=0
        _EmissionColor("Emission color (black = paint)", Color)=(0,0,0,1)
        _Flash("Clear flash", Float)=0
        _Dim("Local dim", Range(0,1))=0
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Band, _Sky, _Ground, _BaseColor;
            float _Ambient, _Cutoff, _Cull;
            CBUFFER_END
            UNITY_INSTANCING_BUFFER_START(Wear)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Tint)
                UNITY_DEFINE_INSTANCED_PROP(float, _Gloss)
                UNITY_DEFINE_INSTANCED_PROP(float, _Rim)
                UNITY_DEFINE_INSTANCED_PROP(float4, _Glint)
                UNITY_DEFINE_INSTANCED_PROP(float, _Emission)
                UNITY_DEFINE_INSTANCED_PROP(float4, _EmissionColor)
                UNITY_DEFINE_INSTANCED_PROP(float, _Flash)
                UNITY_DEFINE_INSTANCED_PROP(float, _Dim)
            UNITY_INSTANCING_BUFFER_END(Wear)
            struct Attributes
            {
                float4 positionOS:POSITION;
                float3 normalOS:NORMAL;
                half4 color:COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings
            {
                float4 positionCS:SV_POSITION;
                float3 positionWS:TEXCOORD0;
                float3 normalWS:TEXCOORD1;
                float2 offset:TEXCOORD2;
                half4 paint:COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            Varyings Vert(Attributes input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input,o);
                o.positionWS=TransformObjectToWorld(input.positionOS.xyz);
                o.positionCS=TransformWorldToHClip(o.positionWS);
                o.normalWS=TransformObjectToWorldNormal(input.normalOS);
                float3 center=TransformObjectToWorld(float3(0,0,0));
                float size=length(TransformObjectToWorldDir(float3(1,0,0),false));
                o.offset=(o.positionWS.xz-center.xz)/max(size,0.0001);
                o.paint=input.color*UNITY_ACCESS_INSTANCED_PROP(Wear,_Tint);
                return o;
            }
            half4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float3 n=normalize(input.normalWS);
                float3 v=IsPerspectiveProjection() ? GetWorldSpaceNormalizeViewDir(input.positionWS) : normalize(UNITY_MATRIX_V[2].xyz);
                Light sun=GetMainLight(TransformWorldToShadowCoord(input.positionWS));
                float nl=saturate(dot(n,sun.direction));
                float3 color=input.paint.rgb*(_Ambient+(1-_Ambient)*nl*sun.color*sun.shadowAttenuation);
                float upward=smoothstep(0.3,0.95,n.y);
                float fresnel=0.04+0.96*pow(1-saturate(dot(n,v)),5);
                float3 reflected=reflect(-v,n);
                float3 environment=lerp(_Ground.rgb,_Sky.rgb,smoothstep(-0.3,0.5,reflected.y));
                color=lerp(color,environment,saturate(fresnel*UNITY_ACCESS_INSTANCED_PROP(Wear,_Rim)));
                float across=dot(input.offset,float2(-0.707107,0.707107));
                // pow has undefined results for negative bases on some GPUs,
                // even with an integer exponent; square distances explicitly.
                float bandDistance=(across-_Band.x)/max(_Band.y,0.001);
                float band=exp(-bandDistance*bandDistance);
                float sheen=0.25*smoothstep(-0.2,0.5,across);
                color+=float3(1,.98,.94)*UNITY_ACCESS_INSTANCED_PROP(Wear,_Gloss)*(band+sheen)*upward*lerp(.3,1,sun.shadowAttenuation);
                float4 sweep=UNITY_ACCESS_INSTANCED_PROP(Wear,_Glint);
                float sweepDistance=(dot(input.positionWS.xz,float2(.894427,-.447214))-sweep.x)/max(sweep.y,.001);
                float glint=exp(-sweepDistance*sweepDistance);
                color+=float3(1,.98,.92)*sweep.z*glint*lerp(.5,1,upward);
                color*=1-saturate(UNITY_ACCESS_INSTANCED_PROP(Wear,_Dim));
                float3 emission=UNITY_ACCESS_INSTANCED_PROP(Wear,_EmissionColor).rgb;
                emission=any(emission>0)?emission:input.paint.rgb;
                color+=emission*UNITY_ACCESS_INSTANCED_PROP(Wear,_Emission);
                color+=UNITY_ACCESS_INSTANCED_PROP(Wear,_Flash);
                return half4(color,1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
    }
}
