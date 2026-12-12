Shader "Funeral/Riverhill Hall/Velvet"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Surface
            {
                float4 clipPos : SV_POSITION;
                float3 local : TEXCOORD0;
                half4 color : TEXCOORD1;
            };

            Surface Vert(float3 p : POSITION, float4 tint : COLOR)
            {
                Surface o;
                float t = _Time.y;
                float flicker = .064*sin(t*5.71+p.x*2.2) + .045*sin(t*8.11-p.z*4.1);
                float3 light = pow(max(tint.rgb, 0), 2.2);
                // The fourth byte identifies flame, leaded glass or the amount of candlelight baked in.
                if (tint.a > .95)
                {
                    p.x += flicker * .071;
                    p.y += .005 * sin(t*10 + p.z*13);
                    light *= 1.56 + flicker;
                }
                else if (tint.a > .68)
                {
                    light *= (.58 + .039*sin(t*.49+p.x*.76)) * smoothstep(.54, 2.24, p.y);
                }
                else
                {
                    light *= .68 + tint.a*flicker;
                }
                o.clipPos = TransformObjectToHClip(p);
                o.local = p;
                o.color = half4(light, tint.a);
                return o;
            }

            half4 Frag(Surface i) : SV_TARGET
            {
                float3 p = i.local;
                float3 light = i.color.rgb;
                float x = abs(p.x);
                if (p.y < .04)
                {
                    // Soft contact at the four marks on the carpet.
                    float dx = min(abs(x-.875), abs(x-2.625));
                    float2 offset = float2(dx*1.75, (p.z-.077)*1.6);
                    float shadow = exp2(-dot(offset,offset)*1.85);
                    float2 feet = float2(abs(dx-.148)*6, p.z*3.65);
                    light *= (1-.76*shadow) * (1-.81*exp2(-dot(feet,feet)*1.9));
                    float2 edge = float2(x-3.34, p.z-.41);
                    light += float3(.14,.039,.006)*exp2(-dot(edge,edge)*2.41);
                }
                // Tint the side walls and recesses to keep faces clear against the set.
                light *= 1-.47*smoothstep(2.35, 4.64, x)*(1-step(.94, i.color.a));
                float3 grain = frac(floor(p*179)*float3(.1031,.103,.0973));
                grain += dot(grain, grain.yzx+33.33);
                light *= .94+.12*frac((grain.x+grain.y)*grain.z);
                #if defined(UNITY_COLORSPACE_GAMMA)
                light = LinearToSRGB(light);
                #endif
                return half4(light, 1);
            }
            ENDHLSL
        }
    }
}
