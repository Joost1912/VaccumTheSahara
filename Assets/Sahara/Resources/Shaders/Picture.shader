Shader "Sahara/Picture"
{
    // The painted ground under the desert: one texel per square metre, laid like tiles.
    Properties
    {
        [NoScaleOffset] _Picture ("Picture", 2D) = "gray" {}
        [NoScaleOffset] _Grain ("Grain (grey)", 2D) = "gray" {}
        _Field ("Left, bottom, width, depth", Vector) = (0, 0, 1, 1)
        _Flat ("Finale: ignore light and hills", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" "Queue"="Geometry+10" }

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float4 _Field;
            float _Flat;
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
            #pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
            #pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
            #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
            #pragma multi_compile_fog
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

            TEXTURE2D(_Picture); SAMPLER(sampler_Picture);
            TEXTURE2D(_Grain);   SAMPLER(sampler_Grain);

            struct V { float4 cs : SV_POSITION; float3 ws : TEXCOORD0; float fog : TEXCOORD1; };

            V vert(float4 pos : POSITION)
            {
                V o;
                o.ws = TransformObjectToWorld(pos.xyz);
                o.cs = TransformWorldToHClip(o.ws);
                o.fog = ComputeFogFactor(o.cs.z);
                return o;
            }

            half4 frag(V i) : SV_Target
            {
                // One texel is exactly one metre, so the texel position is the world position.
                float2 t = i.ws.xz - _Field.xy;
                float2 wide = max(fwidth(t), 1e-4);
                float2 seam = floor(t + 0.5);
                float2 sharp = seam + clamp((t - seam) / wide, -0.5, 0.5);      // hard pixels with a smooth edge
                float2 at = lerp(sharp, t, saturate(max(wide.x, wide.y) - 0.7)) / _Field.zw;
                float3 col = SAMPLE_TEXTURE2D_GRAD(_Picture, sampler_Picture, at, ddx(t) / _Field.zw, ddy(t) / _Field.zw).rgb;

                float3 N = normalize(cross(ddy(i.ws), ddx(i.ws)));              // flat facets
                N *= N.y < 0 ? -1 : 1;
                float2 gap = abs(t - seam);
                float2 line2 = 1 - smoothstep(0.012, 0.030 + wide, gap);
                float joint = max(line2.x, line2.y) * saturate(1.2 - max(wide.x, wide.y) * 9) * (1 - _Flat);
                float grain = SAMPLE_TEXTURE2D(_Grain, sampler_Grain, i.ws.xz / 2.3).r;
                float3 lit = col * lerp(1, lerp(0.82, 1.18, grain), 1 - _Flat) * (1 - 0.38 * joint);

                InputData inp = (InputData)0;
                inp.positionWS = i.ws;
                inp.positionCS = i.cs;
                inp.normalWS = normalize(lerp(N, float3(0, 1, 0), _Flat * 0.8));
                inp.viewDirectionWS = GetWorldSpaceNormalizeViewDir(i.ws);
                inp.shadowCoord = TransformWorldToShadowCoord(i.ws);
                inp.fogCoord = i.fog;
                inp.bakedGI = SampleSH(inp.normalWS);
                inp.normalizedScreenSpaceUV = GetNormalizedScreenSpaceUV(i.cs);
                inp.shadowMask = half4(1, 1, 1, 1);

                SurfaceData s = (SurfaceData)0;
                s.albedo = lit * 0.74;
                s.smoothness = 0.28 * (1 - joint) * (1 - _Flat);
                s.occlusion = 1;
                s.alpha = 1;
                s.normalTS = half3(0, 0, 1);

                half4 c = UniversalFragmentPBR(inp, s);
                c.rgb = lerp(c.rgb, col * lerp(0.9, 1.0, N.y), _Flat * 0.85);
                c.rgb = MixFog(c.rgb, i.fog);
                return half4(c.rgb, 1);
            }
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
