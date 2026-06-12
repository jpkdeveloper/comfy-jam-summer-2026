Shader "Custom/WaystoneSun"
{
    Properties
    {
        [HDR]_SunColor ("Sun Color", Color) = (1.0, 0.78, 0.3, 1)
        [NoScaleOffset]_CenterTexture ("Center Texture", 2D) = "white" {}
        [HDR]_RayColor ("Ray 1 Color", Color) = (1.0, 0.92, 0.6, 1)
        [NoScaleOffset]_RayTexture ("Ray 1 Texture", 2D) = "white" {}
        [HDR]_RayColor2 ("Ray 2 Color", Color) = (1.0, 0.92, 0.6, 1)
        [NoScaleOffset]_RayTexture2 ("Ray 2 Texture", 2D) = "white" {}
        _GlowStrength ("Glow Strength", Range(0, 8)) = 2.0
        _ProjectionRadius ("Projection Radius", Range(0.01, 20.0)) = 5.0

        _CircleRadius ("Circle Radius", Range(0.02, 20.0)) = 0.18
        _EdgeSoftness ("Edge Softness", Range(0.001, 0.2)) = 0.05
        _RayCount ("Ray 1 Count", Range(1, 640)) = 12
        _RayInnerRadius ("Ray 1 Start Radius", Range(0.0, 200.0)) = 0.22
        _RayLength ("Ray 1 Length", Range(0.0, 200.0)) = 0.2
        _RayWidth ("Ray 1 Width", Range(0.001, 10.0)) = 0.14
        _RayCount2 ("Ray 2 Count", Range(1, 640)) = 18
        _RayInnerRadius2 ("Ray 2 Start Radius", Range(0.0, 200.0)) = 0.28
        _RayLength2 ("Ray 2 Length", Range(0.0, 200.0)) = 0.16
        _RayWidth2 ("Ray 2 Width", Range(0.001, 10.0)) = 0.08
        _RotationSpeed ("Rotation Speed", Range(0.0, 3.0)) = 0.3
        _PulseSpeed ("Pulse Speed", Range(0.0, 10.0)) = 3.0
        _PulseStrength ("Pulse Strength", Range(0.0, 1.0)) = 0.25
        _GlowPulseStrength ("Glow Pulse Strength", Range(0.0, 4.0)) = 1.5
    }

    SubShader
    {
        Tags
        {
            "RenderType" = "Transparent"
            "Queue" = "Transparent"
            "RenderPipeline" = "UniversalPipeline"
        }

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode" = "UniversalForward" }

            Blend SrcAlpha One
            ZWrite Off
            Cull Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_CenterTexture);
            SAMPLER(sampler_CenterTexture);
            TEXTURE2D(_RayTexture);
            SAMPLER(sampler_RayTexture);
            TEXTURE2D(_RayTexture2);
            SAMPLER(sampler_RayTexture2);

            struct Attributes
            {
                float4 positionOS : POSITION;
            };

            struct Varyings
            {
                float4 positionHCS : SV_POSITION;
                float2 projectedUv : TEXCOORD0;
            };

            CBUFFER_START(UnityPerMaterial)
                half4 _SunColor;
                half4 _RayColor;
                half4 _RayColor2;
                half _GlowStrength;
                float _ProjectionRadius;
                half _CircleRadius;
                half _EdgeSoftness;
                half _RayCount;
                half _RayInnerRadius;
                half _RayLength;
                half _RayWidth;
                half _RayCount2;
                half _RayInnerRadius2;
                half _RayLength2;
                half _RayWidth2;
                half _RotationSpeed;
                half _PulseSpeed;
                half _PulseStrength;
                half _GlowPulseStrength;
            CBUFFER_END

            Varyings vert(Attributes input)
            {
                Varyings output;
                output.positionHCS = TransformObjectToHClip(input.positionOS.xyz);

                float2 centeredPosition = input.positionOS.xz / max(_ProjectionRadius, 0.0001);
                output.projectedUv = centeredPosition + 0.5;
                return output;
            }

            half4 frag(Varyings input) : SV_Target
            {
                float2 centeredUv = input.projectedUv - 0.5;
                half rawRadius = length(centeredUv);
                half angle = atan2(centeredUv.y, centeredUv.x);

                half distortion = sin(angle * 5.0h + _Time.y * 1.5h) * 0.013h
                                + sin(rawRadius * 12.0h - _Time.y * 2.1h) * 0.008h;
                float2 radialDir = centeredUv / max(rawRadius, 0.0001h);
                float2 distortedUv = centeredUv + radialDir * distortion;
                half radius = length(distortedUv);
                angle = atan2(distortedUv.y, distortedUv.x);

                half angle01_r1 = frac((angle + _Time.y * _RotationSpeed) / TWO_PI + 0.5h);
                half angle01_r2 = frac((angle - _Time.y * _RotationSpeed) / TWO_PI + 0.5h);

                half centerPulseSin = sin(_Time.y * _PulseSpeed);
                half centerPulse = 1.0h - _PulseStrength + _PulseStrength * (centerPulseSin * 0.5h + 0.5h);
                half pulsedCircleRadius = _CircleRadius * centerPulse;

                half rayPulseSin = sin(_Time.y * _PulseSpeed * 0.35h + 1.2h);
                half rayPulse = 1.0h - _PulseStrength * 0.8h + _PulseStrength * 0.8h * (rayPulseSin * 0.5h + 0.5h);

                half circle = 1.0h - smoothstep(pulsedCircleRadius - _EdgeSoftness, pulsedCircleRadius, radius);
                float2 centerUv = distortedUv / max(pulsedCircleRadius, 0.0001h) * 0.5h + 0.5h;
                half centerInBounds = step(0.0h, centerUv.x) * step(centerUv.x, 1.0h) * step(0.0h, centerUv.y) * step(centerUv.y, 1.0h);
                half4 centerSample = SAMPLE_TEXTURE2D(_CenterTexture, sampler_CenterTexture, centerUv);
                half centerMask = circle * centerInBounds * max(centerSample.a, max(centerSample.r, max(centerSample.g, centerSample.b)));

                half rayOuterRadius = _RayInnerRadius + _RayLength;
                half centeredRepeatedAngle = frac(angle01_r1 * _RayCount + 0.5h) - 0.5h;
                half rayProgress = saturate((radius - _RayInnerRadius) / max(_RayLength, 0.0001h));

                half rayRadial = smoothstep(_RayInnerRadius - _EdgeSoftness, _RayInnerRadius, radius);
                rayRadial *= 1.0h - smoothstep(rayOuterRadius - _EdgeSoftness, rayOuterRadius, radius);

                half effectiveRayWidth = min(_RayWidth, 0.98h);
                half segmentUv = centeredRepeatedAngle / max(effectiveRayWidth, 0.0001h) + 0.5h;
                half safeSegmentMask = step(0.08h, segmentUv) * step(segmentUv, 0.92h);
                half paddedSegmentUv = lerp(0.08h, 0.92h, saturate(segmentUv));

                float2 rayUv;
                rayUv.x = lerp(0.02h, 0.98h, 1.0h - rayProgress);
                rayUv.y = paddedSegmentUv;
                half rayTexture = SAMPLE_TEXTURE2D(_RayTexture, sampler_RayTexture, rayUv).a;
                half rays = rayRadial * safeSegmentMask * rayTexture * rayPulse;

                half rayOuterRadius2 = _RayInnerRadius2 + _RayLength2;
                half centeredRepeatedAngle2 = frac(angle01_r2 * _RayCount2 + 0.5h) - 0.5h;
                half rayProgress2 = saturate((radius - _RayInnerRadius2) / max(_RayLength2, 0.0001h));

                half rayRadial2 = smoothstep(_RayInnerRadius2 - _EdgeSoftness, _RayInnerRadius2, radius);
                rayRadial2 *= 1.0h - smoothstep(rayOuterRadius2 - _EdgeSoftness, rayOuterRadius2, radius);

                half effectiveRayWidth2 = min(_RayWidth2, 0.98h);
                half segmentUv2 = centeredRepeatedAngle2 / max(effectiveRayWidth2, 0.0001h) + 0.5h;
                half safeSegmentMask2 = step(0.08h, segmentUv2) * step(segmentUv2, 0.92h);
                half paddedSegmentUv2 = lerp(0.08h, 0.92h, saturate(segmentUv2));

                float2 rayUv2;
                rayUv2.x = lerp(0.02h, 0.98h, 1.0h - rayProgress2);
                rayUv2.y = paddedSegmentUv2;
                half rayTexture2 = SAMPLE_TEXTURE2D(_RayTexture2, sampler_RayTexture2, rayUv2).a;
                half rays2 = rayRadial2 * safeSegmentMask2 * rayTexture2 * rayPulse;

                half visibleMask = max(centerMask, max(rayRadial, rayRadial2));
                if (visibleMask <= 0.001h)
                {
                    return 0;
                }

                half centerGlow = _GlowStrength + _GlowPulseStrength * (centerPulseSin * 0.5h + 0.5h);
                half rayGlow    = _GlowStrength + _GlowPulseStrength * 0.5h * (rayPulseSin * 0.5h + 0.5h);

                half3 color = (_SunColor.rgb * centerSample.rgb) * centerMask * centerGlow;
                color += _RayColor.rgb  * rays  * rayGlow;
                color += _RayColor2.rgb * rays2 * rayGlow;

                half alpha = saturate(centerMask + rays + rays2);

                return half4(color, alpha);
            }
            ENDHLSL
        }
    }
}