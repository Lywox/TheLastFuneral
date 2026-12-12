Shader "Funeral/Riverhill Hall/Candlelight"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Transparent" "Queue"="Transparent" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            Blend One One
            ZWrite Off
            Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct SpriteData
            {
                float4 clipPos : SV_POSITION;
                float2 uv : TEXCOORD0;
                half3 radiance : TEXCOORD1;
            };

            SpriteData Vert(float3 p : POSITION, float2 uv : TEXCOORD0, float2 wave : TEXCOORD1)
            {
                SpriteData o;
                float t = _Time.y;
                float phase = wave.x;
                if (wave.y > .5)
                {
                    p.x += .202*sin(t*.39+phase);
                    p.y += .226*cos(t*.46+phase*2.16);
                    o.radiance = float3(.29,.204,.131) * (.5+.5*sin(phase+t*.8));
                }
                else
                {
                    float flicker = .15*sin(t*5.71+phase) + .09*sin(t*8.11+phase*3);
                    p.x += flicker*.019;
                    o.radiance = float3(.438,.142,.028) * (1+flicker);
                }
                o.clipPos = TransformObjectToHClip(p);
                o.uv = uv;
                return o;
            }

            half4 Frag(SpriteData i) : SV_TARGET
            {
                half r2 = dot(i.uv, i.uv);
                half rim = saturate(1-r2);
                half3 glow = i.radiance * rim * rim * exp2(-r2*5.8);
                #if defined(UNITY_COLORSPACE_GAMMA)
                glow *= 1.3;
                #endif
                return half4(glow, 0);
            }
            ENDHLSL
        }
    }
}
