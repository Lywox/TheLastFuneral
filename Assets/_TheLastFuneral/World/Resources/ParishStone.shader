Shader "Funeral/ParishStone" {
    SubShader {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
        Pass {
            Tags {"LightMode"="UniversalForwardOnly"}
            Cull Off
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            float4 _Lamps[24];
            float _LampCount;

            struct Interpolators {
                float4 clipPos: SV_POSITION;
                float3 world: TEXCOORD0;
                float3 normal: TEXCOORD1;
                float4 color: COLOR;
            };
            Interpolators Vert(float3 pos: POSITION, float3 normal: NORMAL, float4 color: COLOR) {
                Interpolators v;
                v.clipPos = TransformObjectToHClip(pos);
                v.world = TransformObjectToWorld(pos);
                v.normal = TransformObjectToWorldNormal(normal);
                v.color = color;
                return v;
            }
            float Grain(float3 p) {
                p = frac(floor(p)*float3(.1031,.1030,.0973));
                p += dot(p,p.yzx+33.33);
                return frac((p.x+p.y)*p.z);
            }
            half4 Frag(Interpolators i) : SV_TARGET {
                float3 p=i.world, n=normalize(i.normal);
                float3 delta = _WorldSpaceCameraPos - p;
                float dist = length(delta);
                float3 albedo = pow(i.color.rgb,2.2);
                Light key = GetMainLight(TransformWorldToShadowCoord(p));
                float shade = saturate(dot(n,key.direction)*.8+.2)*key.shadowAttenuation;
                float3 bounce = float3(.19,.28,.39)*(.78+.22*n.y);
                float3 light = bounce + shade*float3(.32,.48,.86);
                float amber = 0;
                float halo = 0;
                // Analytic pools avoid per-object additional light limits on a combined mesh.
                [loop] for (int k=0;k<min((int)_LampCount,24);k++) {
                    float4 lamp = _Lamps[k];
                    float3 d = lamp.xyz-p;
                    float d2 = dot(d,d);
                    if(d2>34) continue;
                    float fade = saturate(1-d2*.0294);
                    float nl = saturate(dot(n,d)*rsqrt(.01+d2));
                    amber += lamp.w*fade*fade*(.3+nl)*13/(.76+d2);
                    halo += lamp.w*fade*fade/(.4+7*d2);
                }
                float flicker = .97+.03*sin(_Time.y*4.8+p.x*.9+sin(_Time.y*9.6));
                light += float3(1,.41,.082)*amber*flicker;
                float surface = .926+.084*Grain(p*6)+.069*Grain(p*24);
                float3 lit = surface*albedo*light;
                lit += float3(1,.32,.064)*halo*.73;
                lit += i.color.a * float3(2.5,1.6,.87)*albedo*flicker;
                float fog = 1-exp2(-.00061*dist*dist);
                float3 dusk = lerp(float3(.041,.100,.192),float3(.073,.154,.242),saturate(1-p.y*.36));
                return half4(lerp(lit,dusk,fog),1);
            }
            ENDHLSL
        }
        Pass {
            Name "ShadowCaster"
            Tags {"LightMode"="ShadowCaster"}
            ZWrite On
            ColorMask 0
            Cull Off
            HLSLPROGRAM
            #pragma vertex ShadowVertex
            #pragma fragment ShadowFragment
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 ShadowVertex(float3 p: POSITION,float3 n:NORMAL) : SV_POSITION {
                return TransformObjectToHClip(p - n*.016);
            }
            half4 ShadowFragment(): SV_TARGET {return 0;}
            ENDHLSL
        }
    }
}
