Shader "Custom/Particles/Butterfly AB"
{
    Properties
    {
        [MainTexture] _MainTex("Texture Map", 2D) = "white" {}
        _ButterflySpeed ("Butterfly Speed", Float) = 2
        _ButterflyStrength ("Butterfly Strength", Range(0, 1)) = 0.75
        [Enum(UnityEngine.Rendering.CullMode)] _Cull ("Cull", Integer) = 0
    }

    SubShader
    {
        Tags { "RenderType" = "Transparent" "Queue"="Transparent" "IgnoreProjector"="True" "PreviewType"="Plane" }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull [_Cull]
        Lighting Off 
        ZWrite Off

        Pass
        {
            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Attributes
            {
                half4 positionOS : POSITION;
                half4 color : COLOR;
                half2 uv : TEXCOORD0;
            };

            struct Varyings
            {
                half4 positionHCS : SV_POSITION;
                half4 color : COLOR;
                half2 uv : TEXCOORD0;
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _MainTex_ST;
                half _ButterflySpeed;
                half _ButterflyStrength;
            CBUFFER_END

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                float3 positionOS = IN.positionOS.xyz;
                float centeredUV = IN.uv.x - 0.5;
                float wingAmount = abs(centeredUV * 2.0);
                float wingOpen = 0.5 + 0.5 * cos(_Time.y * _ButterflySpeed * 6.2831853);
                float wingFold = (1.0 - wingOpen) * saturate(_ButterflyStrength * 0.1) * wingAmount;

                positionOS.x *= 1.0 - wingFold;
                
                OUT.positionHCS = TransformObjectToHClip(positionOS);
                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                OUT.color = IN.color;

                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 color = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv) * IN.color;

                return color;
            }
            ENDHLSL
        }
    }
}
