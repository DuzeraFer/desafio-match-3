Shader "Custom/Particles/Butterfly AB"
{
    Properties
    {
        [MainTexture] _MainTex("Texture Map", 2D) = "white" {}
        _MainColor ("Main Color", Color) = (1, 1, 1, 1)
        _Frequency ("Wing Frequency", Float) = 2
        _Amplitude ("Wing Amplitude", Range(0, 1)) = 0.75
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
                half4 _MainColor;
                half _Frequency;
                half _Amplitude;
            CBUFFER_END

            float3 RotateAboutAxisRadians(float3 In, float3 Axis, float Rotation)
            {
                float s, c;
                sincos(Rotation, s, c);
                Axis = normalize(Axis);
                return In * c + cross(Axis, In) * s + Axis * dot(Axis, In) * (1 - c);
            }

            float3 VertexRotateOffset(float3 Position, float mask)
            {
                float time = _Time.y * _Frequency;

                float radian = _Amplitude * sin(time);
                radian *= mask;

                return RotateAboutAxisRadians(Position, float3(0, 1, 0), radian);
            }

            Varyings vert(Attributes IN)
            {
                Varyings OUT;

                float3 positionOS = IN.positionOS.xyz;
                float centeredUV = IN.uv.x - 0.5;

                positionOS.xyz = VertexRotateOffset(positionOS.xyz, centeredUV);
                
                OUT.positionHCS = TransformObjectToHClip(positionOS);
                OUT.uv = TRANSFORM_TEX(IN.uv, _MainTex);
                OUT.color = IN.color;

                return OUT;
            }

            half3 OverlayColor(half3 Albedo, half3 BaseColor)
            {
                float luminance = dot(Albedo.rgb, float3(0.2126, 0.7152, 0.0722));

                float3 shadowColor = lerp(Albedo * BaseColor, BaseColor.rgb, luminance);
                float3 brightColor = lerp(BaseColor.rgb, 1 - 2 * (1 - Albedo.rgb) * (1 - BaseColor.rgb), luminance * 2 - 1);
                float3 overlayColor = lerp(shadowColor, brightColor, luminance);

                return overlayColor.rgb;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                half4 albedo = SAMPLE_TEXTURE2D(_MainTex, sampler_MainTex, IN.uv);

                half3 color = OverlayColor(albedo.rgb, _MainColor.rgb * IN.color.rgb);
                half alpha = albedo.a * _MainColor.a * IN.color.a;

                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}
