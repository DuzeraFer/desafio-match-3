Shader "Custom/UI/Blur"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        
        [Header(Blur Settings)]
        _BlurAmount ("Blur Amount", Range(0, 1)) = 0
        [IntRange] _BlurSamples ("Blur Samples", Range(1, 10)) = 5

        [Header(Stencil)]
        _StencilComp ("Stencil Comparison", Float) = 8
        _Stencil ("Stencil ID", Float) = 0
        _StencilOp ("Stencil Operation", Float) = 0
        _StencilWriteMask ("Stencil Write Mask", Float) = 255
        _StencilReadMask ("Stencil Read Mask", Float) = 255

        _ColorMask ("Color Mask", Float) = 15

        [Toggle(UNITY_UI_ALPHACLIP)] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha
        ColorMask [_ColorMask]

        Pass
        {
            Name "Default"
        HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/UnityInput.hlsl"

            #pragma multi_compile_local _ UNITY_UI_CLIP_RECT
            #pragma multi_compile_local _ UNITY_UI_ALPHACLIP

            struct appdata_t
            {
                half4 vertex   : POSITION;
                half4 color    : COLOR;
                half2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                half4 color    : COLOR;
                half2 texcoord  : TEXCOORD0;
                half4 worldPosition : TEXCOORD1;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            TEXTURE2D(_MainTex);
            SAMPLER(sampler_MainTex);

            CBUFFER_START(UnityPerMaterial)
                half4 _Color;
                half4 _ClipRect;
                half4 _MainTex_ST;
                half _BlurAmount;
                half4 _MainTex_TexelSize;
                half _BlurSamples;
            CBUFFER_END

            v2f vert(appdata_t v)
            {
                v2f OUT;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(OUT);
                OUT.worldPosition = v.vertex;
                OUT.vertex = TransformObjectToHClip(v.vertex.xyz);

                OUT.texcoord = v.texcoord * _MainTex_ST.xy + _MainTex_ST.zw;

                OUT.color = v.color * _Color;
                return OUT;
            }

            half4 ApplyBlur(float2 uv, float blurAmount)
            {
                if (blurAmount <= 0.0)
                    return SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, uv);

                half4 result = half4(0, 0, 0, 0);
                float totalWeight = 0.0;

                const float weights[5] = {0.2486, 0.7046, 1.0, 0.7046, 0.2486};
                float2 offset = _MainTex_TexelSize.xy * blurAmount;

                for (int y = 0; y < _BlurSamples; y++)
                {
                    for (int x = 0; x < _BlurSamples; x++)
                    {
                        float2 sampleUv = uv + offset * float2(float(x) - 2.0, float(y) - 2.0);
                        half4 sample = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, sampleUv);
                        float weight = weights[x] * weights[y];
                        result += sample * weight;
                        totalWeight += weight;
                    }
                }

                return result / totalWeight;
            }


            half4 frag(v2f IN) : SV_Target
            {
                half4 color = ApplyBlur(IN.texcoord, _BlurAmount * 2.5);
                color *= IN.color;

                #ifdef UNITY_UI_CLIP_RECT
                half2 clipPos = IN.worldPosition.xy;
                half2 inside = step(_ClipRect.xy, clipPos) * step(clipPos, _ClipRect.zw);
                color.a *= inside.x * inside.y;
                #endif

                #ifdef UNITY_UI_ALPHACLIP
                clip (color.a - 0.001);
                #endif

                return color;
            }
        ENDHLSL
        }
    }
}