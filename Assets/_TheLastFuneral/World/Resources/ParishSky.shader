Shader "Funeral/ParishSky" {
    SubShader {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Interpolators {float4 clipPos: SV_POSITION; float3 ray:TEXCOORD0;};
            Interpolators Vert(float3 vertex : POSITION) {
                Interpolators v;
                v.clipPos=TransformObjectToHClip(vertex);
                v.ray=vertex;
                return v;
            }
            float Hash(float2 p) {
                float3 q=frac(float3(p.xyx)*float3(.1031,.103,.0973));
                q+=dot(q,q.yzx+33.33);
                return frac((q.x+q.y)*q.z);
            }
            float Noise(float2 p) {
                float2 f=frac(p),cell=floor(p);
                f=f*f*(3-2*f);
                return lerp(lerp(Hash(cell),Hash(cell+float2(1,0)),f.x),
                            lerp(Hash(cell+float2(0,1)),Hash(cell+1),f.x),f.y);
            }
            half4 Frag(Interpolators i) : SV_TARGET {
                float3 d=normalize(i.ray);
                float h=saturate(d.y);
                float3 sky=lerp(float3(.113,.246,.325),float3(.009,.024,.078),smoothstep(.01,.73,h));
                float2 stars=d.xz/(.47+h)*89;
                float star=Hash(floor(stars));
                sky += smoothstep(.944,1,star)*(1-smoothstep(.014,.13,length(frac(stars)-.5)))*smoothstep(.08,.45,h);
                float m=length(d-normalize(float3(-.53,.566,1)));
                float disk=1-smoothstep(.084,.086,m);
                sky += float3(.4,.70,.82)*(.48*exp(-m*6)+.53*exp(-m*13));
                sky += disk*float3(1.19,1.26,1.32)*(.8+.24*Noise(d.xy*37));
                float2 p=d.xz/(.13+h)*float2(2.5,4)+float2(.004*_Time.y,0);
                float clouds=Noise(p)*.58+Noise(p*2.2)*.28+Noise(p*5.5)*.14;
                float mist=smoothstep(.51,.81,clouds)*smoothstep(.03,.22,h);
                sky=lerp(sky,float3(.126,.228,.31)+exp(-m*5)*.27,mist*.72);
                return half4(sky,1);
            }
            ENDHLSL
        }
    }
}
