Shader "Bluzzle/Glow"
{
    Properties { _Intensity("Intensity",Float)=1.5 }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent"}
        Pass
        {
            Blend SrcAlpha One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
            float _Intensity;
            CBUFFER_END
            struct Attributes {float4 positionOS:POSITION;half4 color:COLOR;};
            struct Varyings {float4 positionCS:SV_POSITION;half4 color:COLOR;};
            Varyings Vert(Attributes v){Varyings o;o.positionCS=TransformObjectToHClip(v.positionOS.xyz);o.color=v.color;return o;}
            half4 Frag(Varyings v):SV_Target{return half4(v.color.rgb*_Intensity,v.color.a);}
            ENDHLSL
        }
    }
}
