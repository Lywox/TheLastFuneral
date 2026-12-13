Shader "Funeral/ParishStone" {
    Properties { _Pools ("District light", 2D) = "black" {} }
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
            TEXTURE2D(_Pools);
            SAMPLER(sampler_Pools);
            float4 _Lamps[24];
            float _LampCount;
            float _ParishMist;
            float4 _Excavation;

            struct Interpolators {
                float4 clipPos: SV_POSITION;
                float3 world: TEXCOORD0;
                float3 normal: TEXCOORD1;
                float4 color: COLOR;
            };
            Interpolators Vert(float3 pos: POSITION, float3 normal: NORMAL, float4 color: COLOR) {
                Interpolators v;
                if (color.a>.25 && color.a<.75) {
                    float wind=sin(_Time.y*1.33+pos.z*.74+pos.x*.41);
                    pos.x+=wind*min(.125,max(0,pos.y)*.062);
                }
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
                if (_Excavation.z > 0 && p.y < .003) {
                    float2 edge = abs(p.xz - _Excavation.xy) - _Excavation.zw;
                    clip(max(edge.x,edge.y));
                }
                float3 delta = _WorldSpaceCameraPos - p;
                float dist = length(delta)*(1-unity_OrthoParams.w);
                float3 albedo = pow(i.color.rgb,2.2);
                Light key = GetMainLight(TransformWorldToShadowCoord(p));
                float shade = saturate(dot(n,key.direction)*.8+.2)*key.shadowAttenuation;
                float3 bounce = float3(.19,.28,.39)*(.78+.22*n.y);
                float3 light = bounce + shade*float3(.32,.48,.86);
                float amber = 0;
                float halo = 0;
                // Analytic pools avoid per-object additional light limits on a combined mesh.
                if(abs(p.x)<15 && abs(p.z)<26) {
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
                }
                float lampField=SAMPLE_TEXTURE2D(_Pools,sampler_Pools,p.xz/1024+.5).r;
                amber+=1.75*lampField*saturate(1.1-abs(p.y-2.1)*.095);
                float flicker = .97+.03*sin(_Time.y*4.8+p.x*.9+sin(_Time.y*9.6));
                light += float3(1,.41,.082)*amber*flicker;
                float surface=.915+.08*Grain(p*5)+.07*Grain(p*24);
                float wood=smoothstep(.07,.23,i.color.r-i.color.b);
                float grain=sin(dot(p,float3(3,78,5))+sin(p.x*4+p.z*3)*1.5);
                surface+=wood*.062*grain;
                // Damp weathering and moss collect near the foot of cool masonry.
                float moss=saturate(.9-p.y+.24*Grain(p*3))*(1-wood)*saturate(1-abs(n.y));
                albedo=lerp(albedo,albedo*float3(.53,.86,.46),moss*.48);
                light+=saturate(-p.y*.4)*float3(.08,.17,.16);
                float3 lit = surface*albedo*light;
                lit += float3(1,.32,.064)*halo*.73;
                lit += step(.9,i.color.a) * float3(2.5,1.6,.87)*albedo*flicker;
                float mist=saturate(1-p.y*.81)*(.5+.5*sin(p.x*.42+p.z*.67+_Time.y*.48));
                float fog = 1-exp2(-(.00043+.0045*_ParishMist)*dist*dist-.006*dist*mist);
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
