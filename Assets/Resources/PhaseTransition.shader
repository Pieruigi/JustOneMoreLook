Shader "Hidden/JOML/PhaseTransition"
{
    SubShader
    {
        Tags { "RenderPipeline" = "HDRenderPipeline" }
        Pass
        {
            Name "Phase Transition"
            ZWrite Off
            ZTest Always
            Blend Off
            Cull Off

            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag

            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Common.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"
            #include "Packages/com.unity.render-pipelines.high-definition/Runtime/ShaderLibrary/ShaderVariables.hlsl"

            TEXTURE2D_X(_InputTexture);
            float4 _Interference; // Horizontal distortion, RGB separation, noise, brightness variation
            float4 _Envelope; // Strength, darkening, frequency, elapsed time
            float _NoiseIrregularity;

            struct Attributes
            {
                uint vertexID : SV_VertexID;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct Varyings
            {
                float4 positionCS : SV_POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            Varyings Vert(Attributes input)
            {
                Varyings output;
                UNITY_SETUP_INSTANCE_ID(input);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(output);
                output.positionCS = GetFullScreenTriangleVertexPosition(input.vertexID);
                output.uv = GetFullScreenTriangleTexCoord(input.vertexID);
                return output;
            }

            float Hash(float2 coordinate)
            {
                float3 seed = frac(float3(coordinate.xyx) * 0.1031);
                seed += dot(seed, seed.yzx + 33.33);
                return frac((seed.x + seed.y) * seed.z);
            }

            float SmoothNoise(float row, float time)
            {
                float slice = floor(time);
                float blend = smoothstep(0.0, 1.0, frac(time));
                return lerp(Hash(float2(row, slice)), Hash(float2(row, slice + 1.0)), blend);
            }

            float3 ReadColor(float2 uv)
            {
                return SAMPLE_TEXTURE2D_X(_InputTexture, s_linear_clamp_sampler,
                    ClampAndScaleUVForBilinearPostProcessTexture(saturate(uv))).rgb;
            }

            float4 Frag(Varyings input) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input);
                float2 uv = input.uv;
                float strength = _Envelope.x;
                float clock = _Envelope.z * _Envelope.w;
                float tracking = SmoothNoise(floor(uv.y * 19.0), clock);
                float flutter = SmoothNoise(floor(uv.y * 57.0) + 71.0, clock * 1.4);
                float band = smoothstep(0.45, 0.88, tracking);
                float drift = (SmoothNoise(91.0, clock * 0.65) - 0.5) * 2.0;
                uv.x += strength * _Interference.x * (band * (flutter - 0.5) * 2.0 + drift * 0.18);

                float2 separation = float2(strength * _Interference.y * (0.25 + 0.75 * band), 0.0);
                float3 color = ReadColor(uv);
                color.r = ReadColor(uv + separation).r;
                color.b = ReadColor(uv - separation).b;

                float2 grainCell = floor(input.positionCS.xy * float2(0.72, 0.9));
                float grainTime = clock * 2.4;
                float grainFrame = floor(grainTime);
                float2 grainStep = float2(13.0, 37.0);
                float grain = lerp(Hash(grainCell + grainStep * grainFrame),
                    Hash(grainCell + grainStep * (grainFrame + 1.0)), frac(grainTime)) * 2.0 - 1.0;
                float grainEnvelope = lerp(1.0, lerp(0.35, 1.35, tracking), _NoiseIrregularity);
                float grainResponse = 0.06 + 0.94 * sqrt(saturate(Luminance(color)));
                float exposure = 1.0 + strength * (drift * _Interference.w - _Envelope.y);
                color = max(0.0, color * exposure + grain * grainEnvelope * grainResponse * _Interference.z * strength);
                return float4(color, 1.0);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
