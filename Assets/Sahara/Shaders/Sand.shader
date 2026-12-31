Shader "Sahara/Sand"
{
    Properties
    {
        [NoScaleOffset] _Grain ("Grain (grey)", 2D) = "gray" {}
        [NoScaleOffset][Normal] _GrainN ("Grain normal", 2D) = "bump" {}
        [NoScaleOffset][Normal] _MidN ("Lumps normal", 2D) = "bump" {}
        [NoScaleOffset] _RippleN ("Wind ripples (linear)", 2D) = "bump" {}
        [NoScaleOffset] _Dug ("Dug mask", 2D) = "black" {}
        _SandColor ("Sunlit sand", Color) = (0.83, 0.63, 0.41, 1)
        _CrestColor ("Crests", Color) = (0.93, 0.76, 0.54, 1)
        _LowColor ("Hollows", Color) = (0.70, 0.47, 0.28, 1)
        _DeepColor ("Fresh dug sand", Color) = (0.47, 0.30, 0.17, 1)
        _Field ("Left, bottom, width, depth", Vector) = (-64, -64, 128, 128)
        _Thick ("Mesh knows its sand depth", Float) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _SandColor, _CrestColor, _LowColor, _DeepColor;
            float4 _Field;
            float _Thick;
        CBUFFER_END
        ENDHLSL

        Pass
        {
            Name "ForwardLit"
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile _ _ADDITIONAL_LIGHTS_VERTEX _ADDITIONAL_LIGHTS
            #pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_Grain);   SAMPLER(sampler_Grain);
            TEXTURE2D(_GrainN);  SAMPLER(sampler_GrainN);
            TEXTURE2D(_MidN);    SAMPLER(sampler_MidN);
            TEXTURE2D(_RippleN); SAMPLER(sampler_RippleN);
            TEXTURE2D(_Dug);     SAMPLER(sampler_Dug);

            struct A { float4 pos : POSITION; float3 n : NORMAL; float2 uv : TEXCOORD0; };
            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; float3 n : TEXCOORD1; float fog : TEXCOORD2; float thick : TEXCOORD3; };

            V vert(A i)
            {
                V o;
                o.ws = TransformObjectToWorld(i.pos.xyz);
                o.cs = TransformWorldToHClip(o.ws);
                o.n = TransformObjectToWorldNormal(i.n);
                o.fog = ComputeFogFactor(o.cs.z);
                o.thick = lerp(o.ws.y, i.uv.x, _Thick);
                return o;
            }

            float Hash(float2 p) { p = frac(p * float2(123.34, 456.21)); p += dot(p, p + 45.32); return frac(p.x * p.y); }
            float Noise(float2 p)
            {
                float2 i = floor(p), f = frac(p); f = f * f * (3 - 2 * f);
                return lerp(lerp(Hash(i), Hash(i + float2(1, 0)), f.x), lerp(Hash(i + float2(0, 1)), Hash(i + 1), f.x), f.y);
            }
            float2 Rot(float2 p, float a) { float s = sin(a), c = cos(a); return float2(c * p.x - s * p.y, s * p.x + c * p.y); }

            half4 frag(V i) : SV_Target
            {
                float3 N = normalize(i.n);
                float2 p = i.ws.xz;
                float dist = distance(i.ws, _WorldSpaceCameraPos);
                float2 fieldUv = (p - _Field.xy) / _Field.zw;
                float inside = step(max(abs(fieldUv.x - 0.5), abs(fieldUv.y - 0.5)), 0.5);
                float dug = SAMPLE_TEXTURE2D(_Dug, sampler_Dug, fieldUv).r * inside;
                float slope = 1 - N.y;
                float big = Noise(p * 0.06) * 0.65 + Noise(p * 0.21 + 7) * 0.35;

                // Two rotated scales hide the tiling.
                float g1 = SAMPLE_TEXTURE2D(_Grain, sampler_Grain, p / 1.8).r;
                float g2 = SAMPLE_TEXTURE2D(_Grain, sampler_Grain, Rot(p, 1.1) / 6.7).r;
                float grain = lerp(g1 * 0.6 + g2 * 0.4, g2, saturate(dist / 45));

                float2 nGrain = UnpackNormal(SAMPLE_TEXTURE2D(_GrainN, sampler_GrainN, p / 1.8)).xy;
                float2 nMid = UnpackNormal(SAMPLE_TEXTURE2D(_MidN, sampler_MidN, p / 5.3)).xy;
                float2 warp = float2(Noise(p * 0.35), Noise(p * 0.35 + 19)) * 0.5;
                float2 r1 = SAMPLE_TEXTURE2D(_RippleN, sampler_RippleN, (p + warp) / 2.6).xy * 2 - 1;
                float2 r2 = SAMPLE_TEXTURE2D(_RippleN, sampler_RippleN, (p + warp.yx) / 4.1 + 0.37).xy * 2 - 1;
                float2 ripple = lerp(r1, r2, smoothstep(0.35, 0.65, big));

                float wind = (1 - dug) * smoothstep(0.30, 0.08, slope) * lerp(0.35, 1, smoothstep(0.25, 0.55, big)) * saturate(1.15 - dist / 95);
                float close = saturate(1.1 - dist / 30);
                float2 d = nGrain * (0.55 + 0.6 * dug) * close + nMid * (0.35 + 0.5 * dug) * saturate(1.2 - dist / 70) + ripple * 0.80 * wind;
                float3 n = normalize(N + float3(d.x, 0, d.y));

                float crest = saturate(i.thick * 0.24 - 0.1 + (big - 0.5) * 0.7);
                float3 col = lerp(_LowColor.rgb, _SandColor.rgb, saturate(crest * 2));
                col = lerp(col, _CrestColor.rgb, saturate(crest * 2 - 1));
                col = lerp(col, _LowColor.rgb, saturate(slope * 1.6) * 0.45);
                // Mountains: thin sand on a slope lets the red rock shine through.
                float rock = _Thick * (1 - dug) * smoothstep(1.3, 0.6, i.thick) * smoothstep(0.015, 0.07, slope) * smoothstep(3, 8, i.ws.y);
                col = lerp(col, lerp(float3(0.43, 0.17, 0.08), float3(0.62, 0.29, 0.14), big), rock * 0.8);
                col = lerp(col, _DeepColor.rgb, dug);
                col *= lerp(0.55, 1.45, grain);
                col *= 1 + ripple.y * 0.16 * wind;

                Light sun = GetMainLight();
                float3 view = GetWorldSpaceNormalizeViewDir(i.ws);
                // Single quartz grains that flash as you walk past.
                float2 cell = floor(p * 70); cell -= 512 * floor(cell / 512);      // small numbers, or the hash turns into a grid
                float h = Hash(cell);
                float3 facet = normalize(N + (float3(Hash(cell + 3), 0.5, Hash(cell + 11)) - 0.5) * 1.3);
                float glint = step(0.985, h) * pow(saturate(dot(facet, normalize(sun.direction + view))), 90) * saturate(1 - dist / 14);

                InputData inp = (InputData)0;
                inp.positionWS = i.ws;
                inp.positionCS = i.cs;
                inp.normalWS = n;
                inp.viewDirectionWS = view;
                inp.shadowCoord = TransformWorldToShadowCoord(i.ws);
                inp.fogCoord = i.fog;
                inp.bakedGI = SampleSH(n);
                inp.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.cs);
                inp.shadowMask = half4(1, 1, 1, 1);

                SurfaceData s = (SurfaceData)0;
                s.albedo = col;
                s.smoothness = 0.16;
                s.occlusion = lerp(1, 0.75, dug * saturate(slope * 2));
                s.alpha = 1;
                s.normalTS = half3(0, 0, 1);
                s.emission = glint * sun.color * 0.6;

                half4 c = UniversalFragmentPBR(inp, s);
                c.rgb = MixFog(c.rgb, i.fog);
                return half4(c.rgb, 1);
            }
            ENDHLSL
        }

        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZWrite On ZTest LEqual ColorMask 0
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
            float3 _LightDirection, _LightPosition;
            float4 vert(float4 pos : POSITION, float3 n : NORMAL) : SV_POSITION
            {
                float3 ws = TransformObjectToWorld(pos.xyz), nw = TransformObjectToWorldNormal(n);
                #if _CASTING_PUNCTUAL_LIGHT_SHADOW
                    float3 l = normalize(_LightPosition - ws);
                #else
                    float3 l = _LightDirection;
                #endif
                return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(ws, nw, l)));
            }
            half4 frag() : SV_Target { return 0; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ZWrite On ColorMask R
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            float4 vert(float4 pos : POSITION) : SV_POSITION { return TransformObjectToHClip(pos.xyz); }
            half4 frag(float4 cs : SV_POSITION) : SV_Target { return cs.z; }
            ENDHLSL
        }

        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormals" }
            ZWrite On
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            struct V { float4 cs : SV_POSITION; float3 n : TEXCOORD0; };
            V vert(float4 pos : POSITION, float3 n : NORMAL) { V o; o.cs = TransformObjectToHClip(pos.xyz); o.n = TransformObjectToWorldNormal(n); return o; }
            half4 frag(V i) : SV_Target { return half4(NormalizeNormalPerPixel(i.n), 0); }
            ENDHLSL
        }
    }
}
