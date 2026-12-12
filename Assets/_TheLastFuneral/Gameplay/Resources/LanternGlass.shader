Shader "Funeral/LanternGlass" {
    SubShader {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
        Pass {
            Tags {"LightMode"="UniversalForwardOnly"}
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Glass {
                float4 clipPos:SV_POSITION;
                float3 world:TEXCOORD0;
                float3 normal:TEXCOORD1;
                float3 pane:TEXCOORD2;
            };
            Glass Vert(float3 p:POSITION, float3 normal:NORMAL, float3 rest:TEXCOORD1) {
                Glass o;
                o.clipPos=TransformObjectToHClip(p);
                o.world=TransformObjectToWorld(p);
                o.normal=TransformObjectToWorldNormal(normal);
                o.pane=rest;
                return o;
            }
            half4 Frag(Glass i):SV_Target {
                float t=_Time.y;
                float wick=.92+.038*sin(5*t+sin(11*t))+.027*sin(14*t);
                float3 view=GetWorldSpaceNormalizeViewDir(i.world);
                float incidence=saturate(dot(view, normalize(i.normal)));
                float y=i.pane.y+.09*sin(t*2.9);
                float grain=sin(620*i.pane.x+390*i.pane.z+sin(25*i.pane.y))*.035;
                float core=saturate((1-y*y)*(.28+.76*incidence)+grain);
                half3 honey=lerp(half3(.78,.17,.015),half3(1.85,.88,.185),core);
                honey+=half3(.15,.14,.34)*pow(core,5);
                return half4(honey*wick,1);
            }
            ENDHLSL
        }
    }
}
