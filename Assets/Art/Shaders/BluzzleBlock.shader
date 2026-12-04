Shader "Bluzzle/Block"
{
    Properties
    {
        [HideInInspector] _DragOverlay("Drag depth priority", Float)=0
        _GardenAtlas("Botanical transfers", 2D)="white"{}
        _InlayUV("Transfer centre / tile extent", Vector)=(0,0,0,0)
        _PlateIndex("Plate bounds", Float)=-1
        _Ink("Transfer opacity", Float)=0
        _InlayTint("Pigment", Color)=(1,1,1,1)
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
        _ClearPreview("Clear preview: seam orientation and strength", Vector)=(0,0,0,0)
        [HideInInspector] _ShatterMotion("Shatter progress and impact", Vector)=(0,0,0,0)
        [HideInInspector] _ActionAccent("Activity on the tile face", Vector)=(0,0,0,0)
        _Dim("Local dim", Range(0,1))=0
    }
    SubShader
    {
        // Inlays and face shading use each tile's local mesh coordinates.
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "DisableBatching"="True" }
        HLSLINCLUDE
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            TEXTURE2D(_GardenAtlas); SAMPLER(sampler_GardenAtlas);
            CBUFFER_START(UnityPerMaterial)
            float4 _Band, _Sky, _Ground, _BaseColor;
            float _Ambient, _Cutoff, _Cull, _DragOverlay;
            CBUFFER_END
            UNITY_INSTANCING_BUFFER_START(Wear)
                UNITY_DEFINE_INSTANCED_PROP(float4, _InlayUV)
                UNITY_DEFINE_INSTANCED_PROP(float4, _InlayTint)
                UNITY_DEFINE_INSTANCED_PROP(float, _Ink)
                UNITY_DEFINE_INSTANCED_PROP(float, _PlateIndex)
                UNITY_DEFINE_INSTANCED_PROP(float4, _ClearPreview)
                UNITY_DEFINE_INSTANCED_PROP(float4, _ShatterMotion)
                UNITY_DEFINE_INSTANCED_PROP(float4, _ActionAccent)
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
                float3 shardPivot:TEXCOORD1;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            struct Varyings
            {
                float4 positionCS:SV_POSITION;
                float3 positionWS:TEXCOORD0;
                float3 normalWS:TEXCOORD1;
                float2 offset:TEXCOORD2;
                half tileFace:TEXCOORD3;
                half4 paint:COLOR;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };
            float3 TurnShard(float3 p,float2 yaw,float2 tilt)
            {
                float3 q=float3(yaw.y*p.x+yaw.x*p.z,p.y,yaw.y*p.z-yaw.x*p.x);
                return float3(q.x,tilt.y*q.y-tilt.x*q.z,tilt.x*q.y+tilt.y*q.z);
            }

            Varyings Vert(Attributes input)
            {
                Varyings o;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_TRANSFER_INSTANCE_ID(input,o);
                float3 positionOS=input.positionOS.xyz;
                float3 normal=input.normalOS;
                float4 shatter=UNITY_ACCESS_INSTANCED_PROP(Wear,_ShatterMotion);
                float t=shatter.x;
                if(t>0)
                {
                    float3 pivot=input.shardPivot;
                    float separation=1-pow(1-saturate(t*1.25),3);
                    float remaining=1-smoothstep(.31,1,t);
                    float2 yaw,tilt;
                    sincos(separation*(pivot.x*pivot.z>0?.54:-.54),yaw.x,yaw.y);
                    sincos(separation*(pivot.z>0?.52:-.61),tilt.x,tilt.y);
                    positionOS=pivot+TurnShard((positionOS-pivot)*remaining,yaw,tilt);
                    positionOS.xz+=pivot.xz*separation*shatter.y;
                    positionOS.y+=sin(3.141593*t)*.175*shatter.y-.21*smoothstep(.34,1,t);
                    normal=TurnShard(normal,yaw,tilt);
                }
                o.positionWS=TransformObjectToWorld(positionOS);
                o.positionCS=TransformWorldToHClip(o.positionWS);
                if(_DragOverlay>.5)
                {
                    // Preserve XY and relative self-depth, but move the whole piece in
                    // front of board geometry. UI at camera depth .5 remains in front.
                    float4 priority=mul(UNITY_MATRIX_P,float4(0,0,-2,1));
                    o.positionCS.z=lerp(priority.z/priority.w*o.positionCS.w,o.positionCS.z,.005);
                }
                o.normalWS=TransformObjectToWorldNormal(normal);
                o.offset=input.positionOS.xz;
                o.tileFace=input.normalOS.y;
                o.paint=input.color*UNITY_ACCESS_INSTANCED_PROP(Wear,_Tint);
                return o;
            }
            float SegmentDistance(float2 p,float2 a,float2 b)
            {
                float2 v=b-a;
                return length(p-a-v*saturate(dot(p-a,v)/dot(v,v)));
            }

            // The four seams use the same junction and endpoints as CeramicShards.
            float Seam(float2 p)
            {
                float2 center=float2(-.055,.035);
                return min(min(SegmentDistance(p,center,float2(-.45,-.14)),
                               SegmentDistance(p,center,float2(.45,.10))),
                           min(SegmentDistance(p,center,float2(-.18,-.45)),
                               SegmentDistance(p,center,float2(.105,.45))));
            }
            half4 Frag(Varyings input):SV_Target
            {
                UNITY_SETUP_INSTANCE_ID(input);
                float3 n=normalize(input.normalWS);
                float3 v=IsPerspectiveProjection() ? GetWorldSpaceNormalizeViewDir(input.positionWS) : normalize(UNITY_MATRIX_V[2].xyz);
                Light sun=GetMainLight(TransformWorldToShadowCoord(input.positionWS));
                float shadow=_DragOverlay>.5?1:sun.shadowAttenuation;
                float nl=saturate(dot(n,sun.direction));
                float3 color=input.paint.rgb*(_Ambient+(1-_Ambient)*nl*sun.color*shadow);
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
                color+=float3(1,.98,.94)*UNITY_ACCESS_INSTANCED_PROP(Wear,_Gloss)*(band*.42+sheen*.75)*upward*lerp(.3,1,shadow);
                float4 sweep=UNITY_ACCESS_INSTANCED_PROP(Wear,_Glint);
                float sweepDistance=(dot(input.positionWS.xz,float2(.894427,-.447214))-sweep.x)/max(sweep.y,.001);
                float glint=exp(-sweepDistance*sweepDistance);
                color+=float3(1,.98,.92)*sweep.z*glint*lerp(.5,1,upward);
                color*=1-saturate(UNITY_ACCESS_INSTANCED_PROP(Wear,_Dim));
                float3 emission=UNITY_ACCESS_INSTANCED_PROP(Wear,_EmissionColor).rgb;
                emission=any(emission>0)?emission:input.paint.rgb;
                color+=emission*UNITY_ACCESS_INSTANCED_PROP(Wear,_Emission);
                color+=UNITY_ACCESS_INSTANCED_PROP(Wear,_Flash);
                float4 preview=UNITY_ACCESS_INSTANCED_PROP(Wear,_ClearPreview);
                if(preview.z>0.5)
                {
                    float edge=max(abs(input.offset.x),abs(input.offset.y));
                    float rim=smoothstep(.32,.35,edge)*(1-smoothstep(.425,.45,edge));
                    color=lerp(color,input.paint.rgb*.42,rim*.80*smoothstep(.65,.90,n.y));
                }
                // Shade the transfer against its own tile normal during a turnover.
                float face=saturate(input.tileFace);
                float ink=UNITY_ACCESS_INSTANCED_PROP(Wear,_Ink);
                if(ink>.001 && face>.58)
                {
                    float4 region=UNITY_ACCESS_INSTANCED_PROP(Wear,_InlayUV);
                    float2 uv=region.xy+clamp(input.offset*1.20,-.498,.498)*region.zw;
                    float4 pigment=SAMPLE_TEXTURE2D(_GardenAtlas,sampler_GardenAtlas,uv);
                    float plate=UNITY_ACCESS_INSTANCED_PROP(Wear,_PlateIndex);
                    if(plate<0) pigment.a*=all(abs(uv-region.xy)<=.0623);
                    if(plate>=0)
                    {
                        float2 lo=float2(fmod(plate,2)*.5,(2-floor(plate*.5))/3.0);
                        pigment.a*=all(uv>=lo)&&all(uv<=lo+float2(.5,1.0/3.0));
                    }
                    color=lerp(color,pigment.rgb*UNITY_ACCESS_INSTANCED_PROP(Wear,_InlayTint).rgb*(.88+.12*nl),
                               pigment.a*ink*smoothstep(.60,.91,face));
                }
                if(preview.x>.5)
                {
                    float2 p=input.offset;
                    if(preview.x==2)p=float2(-p.y,p.x);
                    if(preview.x==3)p=-p;
                    if(preview.x==4)p=float2(p.y,-p.x);
                    float d=Seam(p);
                    float edge=max(fwidth(d),.006);
                    float mask=smoothstep(.48,.81,n.y)*preview.w;
                    float bevel=1-smoothstep(.012,.043,Seam(p+float2(.014,-.015)));
                    float cut=1-smoothstep(.011,.014+edge,d);
                    color=lerp(color,lerp(color,float3(1,.87,.63),.44),mask*bevel*.74);
                    color=lerp(color,color*.22,mask*cut*.91);
                }
                float4 accent=UNITY_ACCESS_INSTANCED_PROP(Wear,_ActionAccent);
                if(accent.x>0)
                {
                    if(accent.z>1.5)
                    {
                        float dist=(across-lerp(-.62,.62,accent.y))/.115;
                        color+=float3(1,.86,.64)*exp(-dist*dist)*accent.x*smoothstep(.60,.95,face);
                    }
                    else
                    {
                        float radius=length(input.offset);
                        float approach=1-pow(1-accent.y,2);
                        float ring=1-smoothstep(.018,.060,abs(radius-lerp(.07,.43,approach)));
                        float body=1-smoothstep(.12,.49,radius);
                        float tint=saturate(ring*.79+body*.44);
                        float3 pigment=accent.z>.5?float3(.86,.97,.56):float3(.98,.56,.14);
                        color=lerp(color,pigment,tint*accent.x*smoothstep(.52,.92,face));
                    }
                }
                float4 shatter=UNITY_ACCESS_INSTANCED_PROP(Wear,_ShatterMotion);
                if(shatter.x>0)
                {
                    float cutEdge=pow(1-saturate(dot(n,v)),2)*(1-smoothstep(.12,.6,shatter.x));
                    color+=float3(.30,.22,.10)*cutEdge*shatter.y;
                }
                return half4(color,1);
            }
        ENDHLSL

        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile_instancing
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On
            ColorMask R
            HLSLPROGRAM
            #pragma target 3.0
            #pragma vertex Vert
            #pragma fragment Depth
            #pragma multi_compile_instancing
            float Depth(Varyings input):SV_Target {return input.positionCS.z;}
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
    }
}
