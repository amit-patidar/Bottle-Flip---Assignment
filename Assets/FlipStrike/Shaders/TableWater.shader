Shader "FlipStrike/TableWater"
{
    Properties { _Deep("Deep",Color)=(.015,.14,.24,1) _Shallow("Shallow",Color)=(.02,.45,.58,1) _Foam("Light",Color)=(.35,.87,.9,1) }
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Tags { "LightMode"="UniversalForward" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            struct A { float4 p:POSITION; float3 n:NORMAL; float2 uv:TEXCOORD0; };
            struct V { float4 p:SV_POSITION; float3 world:TEXCOORD0; float3 normal:TEXCOORD1; };
            CBUFFER_START(UnityPerMaterial)
            float4 _Deep,_Shallow,_Foam;
            CBUFFER_END
            V vert(A v) { V o; o.world=TransformObjectToWorld(v.p.xyz); o.p=TransformWorldToHClip(o.world); o.normal=TransformObjectToWorldNormal(v.n); return o; }
            half4 frag(V i):SV_Target
            {
                float t=_Time.y;
                float2 p=i.world.xz;
                float a=sin(p.x*2+sin(p.y*2+t*.4)*1.5+t*.3)+sin(p.y*2.5+cos(p.x*1.6-t*.3)*1.3);
                float caustic=pow(saturate(1-abs(a)*2.5),5);
                float3 n=normalize(i.normal+float3(sin(p.x*4+t)*.035,0,cos(p.y*3.2-t)*.035));
                float3 eye=normalize(GetWorldSpaceViewDir(i.world));
                Light light=GetMainLight(TransformWorldToShadowCoord(i.world));
                float fresnel=pow(1-saturate(dot(n,eye)),3);
                float shine=pow(saturate(dot(n,normalize(light.direction+eye))),110);
                float depth=saturate(.45+p.y*.04+sin(p.x*.4+p.y*.2)*.13);
                float3 base=lerp(_Deep.rgb,_Shallow.rgb,depth);
                float3 col=base*(.65+.35*light.shadowAttenuation)+_Foam.rgb*(caustic*.10+fresnel*.2+shine*.7);
                return half4(col,1);
            }
            ENDHLSL
        }
    }
}
