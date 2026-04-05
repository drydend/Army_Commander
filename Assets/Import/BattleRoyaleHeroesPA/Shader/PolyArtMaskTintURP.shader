Shader "Custom/URP_PolyArtMaskTint"
{
    Properties
    {
        _PolyArtAlbedo("PolyArtAlbedo", 2D) = "white" {}
        _Mask01("Mask01", 2D) = "white" {}
        _Mask02("Mask02", 2D) = "white" {}
        _Emission("Emission", 2D) = "black" {}

        _Color01("Color01", Color) = (1,0,0,0)
        _Color02("Color02", Color) = (0,1,0,0)
        _Color03("Color03", Color) = (0,0,1,0)
        _Color04("Color04", Color) = (1,0,1,0)
        _Color05("Color05", Color) = (1,0.5,0,0)
        _Color06("Color06", Color) = (1,1,0,0)

        _Color01Power("Color01Power", Range(0,6)) = 1
        _Color02Power("Color02Power", Range(0,6)) = 1
        _Color03Power("Color03Power", Range(0,6)) = 1
        _Color04Power("Color04Power", Range(0,6)) = 1
        _Color05Power("Color05Power", Range(0,6)) = 1
        _Color06Power("Color06Power", Range(0,6)) = 1

        [HDR]_EmissionColor("EmissionColor", Color) = (1,1,1,0)
        _EmissionPower("EmissionPower", Range(0,4)) = 1

        _Smoothness("Smoothness", Range(0,1)) = 0.5
        _Metallic("Metallic", Range(0,1)) = 0
    }

    SubShader
    {
        Tags { "RenderPipeline"="UniversalRenderPipeline" "RenderType"="Opaque" }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }

            HLSLPROGRAM

            #pragma vertex vert
            #pragma fragment frag

            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS
            #pragma multi_compile _ _ADDITIONAL_LIGHTS
            #pragma multi_compile _ _SHADOWS_SOFT

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            struct Attributes
            {
                float4 positionOS : POSITION;
                float3 normalOS   : NORMAL;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float3 positionWS  : TEXCOORD0;
                float3 normalWS    : TEXCOORD1;
                float2 uv          : TEXCOORD2;
            };

            TEXTURE2D(_PolyArtAlbedo); SAMPLER(sampler_PolyArtAlbedo);
            TEXTURE2D(_Mask01); SAMPLER(sampler_Mask01);
            TEXTURE2D(_Mask02); SAMPLER(sampler_Mask02);
            TEXTURE2D(_Emission); SAMPLER(sampler_Emission);

            float4 _Color01, _Color02, _Color03;
            float4 _Color04, _Color05, _Color06;

            float _Color01Power, _Color02Power, _Color03Power;
            float _Color04Power, _Color05Power, _Color06Power;

            float4 _EmissionColor;
            float _EmissionPower;

            float _Smoothness;
            float _Metallic;

            Varyings vert (Attributes v)
            {
                Varyings o;
                o.positionHCS = TransformObjectToHClip(v.positionOS.xyz);
                o.positionWS = TransformObjectToWorld(v.positionOS.xyz);
                o.normalWS = TransformObjectToWorldNormal(v.normalOS);
                o.uv = v.uv;
                return o;
            }

            half4 frag (Varyings i) : SV_Target
            {
                float2 uv = i.uv;

                float4 baseTex = SAMPLE_TEXTURE2D(_PolyArtAlbedo, sampler_PolyArtAlbedo, uv);
                float4 mask1 = SAMPLE_TEXTURE2D(_Mask01, sampler_Mask01, uv);
                float4 mask2 = SAMPLE_TEXTURE2D(_Mask02, sampler_Mask02, uv);

                float3 tint =
                    min(mask1.r, _Color01.rgb) * _Color01Power +
                    min(mask1.g, _Color02.rgb) * _Color02Power +
                    min(mask1.b, _Color03.rgb) * _Color03Power +
                    min(mask2.r, _Color04.rgb) * _Color04Power +
                    min(mask2.g, _Color05.rgb) * _Color05Power +
                    min(mask2.b, _Color06.rgb) * _Color06Power;

                float maskSum = mask1.r + mask1.g + mask1.b + mask2.r + mask2.g + mask2.b;

                float3 albedo = lerp(baseTex.rgb, saturate(baseTex.rgb * tint), maskSum);

                float3 emissionTex = SAMPLE_TEXTURE2D(_Emission, sampler_Emission, uv).rgb;
                float3 emission = saturate(emissionTex * _EmissionColor.rgb) * _EmissionPower;

                InputData inputData = (InputData)0;
                inputData.positionWS = i.positionWS;
                inputData.normalWS = normalize(i.normalWS);
                inputData.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.positionWS);
                inputData.shadowCoord = TransformWorldToShadowCoord(i.positionWS);

                SurfaceData surfaceData = (SurfaceData)0;
                surfaceData.albedo = albedo;
                surfaceData.metallic = _Metallic;
                surfaceData.smoothness = _Smoothness;
                surfaceData.normalTS = float3(0,0,1);
                surfaceData.emission = emission;
                surfaceData.occlusion = 1;
                surfaceData.alpha = 1;

                return UniversalFragmentPBR(inputData, surfaceData);
            }

            ENDHLSL
        }
    }
}