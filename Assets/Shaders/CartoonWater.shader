Shader "Custom/CartoonWater"
{
    Properties
    {
        _ShallowColor      ("Shallow Color",       Color) = (0.30, 0.85, 0.80, 0.75)
        _DeepColor         ("Deep Color",          Color) = (0.05, 0.38, 0.55, 1.00)
        _HighlightColor    ("Highlight Color",     Color) = (0.60, 0.95, 0.92, 1.00)
        _FoamColor         ("Foam Color",          Color) = (0.92, 1.00, 1.00, 1.00)

        _NoiseScale        ("Noise Scale",         Float) = 2.5
        _ScrollSpeed       ("Scroll Speed",        Float) = 0.08
        _WarpStrength      ("Warp Strength",       Float) = 0.20
        _WarpSpeed         ("Warp Speed",          Float) = 0.04

        _WaveHeight        ("Wave Height",         Float) = 0.08
        _WaveFrequency     ("Wave Frequency",      Float) = 1.2
        _WaveSpeed         ("Wave Speed",          Float) = 0.8

        _DepthFadeDistance ("Depth Fade Distance", Float) = 3.0
        _FoamDistance      ("Foam Distance",       Float) = 0.45
        _FoamNoiseScale    ("Foam Noise Scale",    Float) = 5.0
        _FoamNoiseSpeed    ("Foam Noise Speed",    Float) = 0.10
        _SurfaceFoamWidth  ("Surface Foam Width",  Float) = 0.10
        _SurfaceFoamCount  ("Surface Foam Lines",  Float) = 4.0
    }

    SubShader
    {
        Tags
        {
            "RenderType"     = "Transparent"
            "Queue"          = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off

        Pass
        {
            Name "CartoonWaterPass"
            Tags { "LightMode" = "UniversalForward" }

            HLSLPROGRAM
            #pragma vertex   vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

            CBUFFER_START(UnityPerMaterial)
                float4 _ShallowColor;
                float4 _DeepColor;
                float4 _HighlightColor;
                float4 _FoamColor;

                float  _NoiseScale;
                float  _ScrollSpeed;
                float  _WarpStrength;
                float  _WarpSpeed;

                float  _WaveHeight;
                float  _WaveFrequency;
                float  _WaveSpeed;

                float  _DepthFadeDistance;
                float  _FoamDistance;
                float  _FoamNoiseScale;
                float  _FoamNoiseSpeed;
                float  _SurfaceFoamWidth;
                float  _SurfaceFoamCount;
            CBUFFER_END

            float hash(float2 p)
            {
                p = frac(p * float2(127.1, 311.7));
                p += dot(p, p + 19.19);
                return frac(p.x * p.y);
            }

            float vnoise(float2 p)
            {
                float2 i = floor(p);
                float2 f = frac(p);
                float2 u = f * f * (3.0 - 2.0 * f);
                return lerp(
                    lerp(hash(i),                hash(i + float2(1, 0)), u.x),
                    lerp(hash(i + float2(0, 1)), hash(i + float2(1, 1)), u.x),
                    u.y);
            }

            float fbm(float2 p)
            {
                return vnoise(p)              * 0.50
                     + vnoise(p * 2.1 + 5.3) * 0.33
                     + vnoise(p * 4.7 + 2.1) * 0.17;
            }

            struct Attributes
            {
                float4 positionOS : POSITION;
                float2 uv         : TEXCOORD0;
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 worldXZ    : TEXCOORD0;
                float4 screenPos  : TEXCOORD1;
            };

            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                float3 worldPos = TransformObjectToWorld(IN.positionOS.xyz);
                float wave = sin(worldPos.x * _WaveFrequency       + _Time.y * _WaveSpeed)
                           + sin(worldPos.z * _WaveFrequency * 0.7 + _Time.y * _WaveSpeed * 1.3);
                worldPos.y    += wave * _WaveHeight * 0.5;
                OUT.positionCS = TransformWorldToHClip(worldPos);
                OUT.worldXZ    = worldPos.xz;
                OUT.screenPos  = ComputeScreenPos(OUT.positionCS);
                return OUT;
            }

            half4 frag(Varyings IN) : SV_Target
            {
                float  t  = _Time.y;
                float2 uv = IN.worldXZ * _NoiseScale;

                float2 warpUV = uv * 0.5 + t * _WarpSpeed;
                float2 warp   = (float2(fbm(warpUV), fbm(warpUV + float2(3.7, 1.9))) * 2.0 - 1.0)
                              * _WarpStrength;

                float2 uvA = uv + warp
                           + float2( t * _ScrollSpeed,       t * _ScrollSpeed * 0.6);
                float2 uvB = uv * 0.75 + warp * 0.7
                           + float2(-t * _ScrollSpeed * 0.5, t * _ScrollSpeed * 0.9);

                float pattern = fbm(uvA) * 0.55 + fbm(uvB) * 0.45;

                float dark = step(pattern, 0.38);
                float high = step(0.68, pattern);
                float mid  = 1.0 - dark - high;

                float2 screenUV  = IN.screenPos.xy / IN.screenPos.w;
                float  rawDepth  = SampleSceneDepth(screenUV);
                float  sceneDep  = LinearEyeDepth(rawDepth, _ZBufferParams);
                float  surfDep   = LinearEyeDepth(IN.positionCS.z, _ZBufferParams);
                float  depthDiff = sceneDep - surfDep;

                float  depthT    = saturate(depthDiff / _DepthFadeDistance);
                float4 baseColor = lerp(_ShallowColor, _DeepColor, depthT);

                float4 waterColor;
                waterColor.rgb = baseColor.rgb * (dark * 0.70 + mid * 1.00)
                               + lerp(baseColor.rgb, _HighlightColor.rgb, 0.65) * high;
                waterColor.a = baseColor.a;

                float contour     = frac(pattern * _SurfaceFoamCount + t * 0.03);
                float surfaceFoam = step(1.0 - _SurfaceFoamWidth, contour);

                float2 foamUV    = IN.worldXZ * _FoamNoiseScale + t * _FoamNoiseSpeed;
                float  foamN     = fbm(foamUV) * 0.55 + fbm(foamUV * 2.3 + 7.1) * 0.45;
                float  foamEdge  = _FoamDistance * (0.6 + foamN * 0.8);
                float  shoreFoam = step(0.4, 1.0 - smoothstep(0.0, foamEdge, depthDiff));

                float  foam = saturate(surfaceFoam + shoreFoam);

                float4 finalColor = lerp(waterColor, _FoamColor, foam);
                finalColor.a      = lerp(waterColor.a, 1.0, foam);

                return finalColor;
            }
            ENDHLSL
        }
    }

    FallBack "Hidden/InternalErrorShader"
}
