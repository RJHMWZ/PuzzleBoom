Shader "Bluzzle/Background"
{
    Properties
    {
        _Top("Top", Color) = (0.025,0.023,0.07,1)
        _Bottom("Bottom", Color) = (0.004,0.004,0.015,1)
        _Glow("Pool color", Color) = (0.05,0.045,0.14,1)
        _Pool("World XZ center / radii", Vector) = (0,0,6,10)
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
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float4 _Top, _Bottom, _Glow, _Pool;
            CBUFFER_END
            struct Attributes { float4 positionOS:POSITION; };
            struct Varyings { float4 positionCS:SV_POSITION; float3 positionWS:TEXCOORD0; };
            Varyings Vert(Attributes input)
            {
                Varyings o;
                o.positionWS = TransformObjectToWorld(input.positionOS.xyz);
                o.positionCS = TransformWorldToHClip(o.positionWS);
                return o;
            }
            half4 Frag(Varyings input):SV_Target
            {
                float4 clip = TransformWorldToHClip(input.positionWS);
                float2 screen = clip.xy / clip.w;
                // Projection flipping must not invert the world-relative vertical gradient.
                screen.y *= _ProjectionParams.x;
                float3 color = lerp(_Bottom.rgb, _Top.rgb, smoothstep(-1.0,1.0,screen.y));
                float2 d = (input.positionWS.xz - _Pool.xy) / max(_Pool.zw,0.001);
                color = lerp(color, _Glow.rgb, exp(-2.0*dot(d,d)));
                color *= 1.0-0.35*smoothstep(0.7,1.6,length(screen*float2(1,0.75)));
                Light sun = GetMainLight(TransformWorldToShadowCoord(input.positionWS));
                color *= lerp(1.0,sun.shadowAttenuation,0.6);
                // Triangular noise in display space: one 8-bit step, independent of resolution.
                float2 p = input.positionCS.xy;
                float a = frac(sin(dot(p,float2(12.9898,78.233)))*43758.5453);
                float b = frac(sin(dot(p,float2(39.3468,11.1351)))*24634.6345);
                float3 display = LinearToSRGB(max(color,0));
                color = SRGBToLinear(saturate(display+(a+b-1)/255.0));
                return half4(color,1);
            }
            ENDHLSL
        }
    }
}
