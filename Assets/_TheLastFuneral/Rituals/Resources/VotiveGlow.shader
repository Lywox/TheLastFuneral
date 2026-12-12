Shader "TheLastFuneral/VotiveGlow"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent+10" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off
            ZWrite Off
            Blend One One
            ColorMask RGB
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Input
            {
                float4 vertex : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
                float2 offset : TEXCOORD1;
            };
            struct Output
            {
                float4 position : SV_POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };

            Output Vert(Input v)
            {
                Output o;
                float3 pos = TransformWorldToView(TransformObjectToWorld(v.vertex.xyz));
                pos.xy += v.offset;
                o.position = TransformWViewToHClip(pos);
                o.color = v.color;
                o.uv = v.uv;
                return o;
            }

            half4 Frag(Output i) : SV_Target
            {
                // Ribbon UVs span only Y. Sparks span both axes and have a much finer core.
                float2 d = abs(i.uv);
                half rim = saturate(1.0 - length(d));
                half flame = saturate(1.0 - (d.x + d.y + 18.0 * d.x * d.y));
                half light = rim * rim * 0.19h + flame * flame;
                return half4(i.color.rgb * (i.color.a * light), 0);
            }
            ENDHLSL
        }
    }
}
