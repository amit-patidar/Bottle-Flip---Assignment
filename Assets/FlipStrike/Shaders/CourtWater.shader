Shader "FlipStrike/CourtWater"
{
    Properties
    {
        _Deep("Deep", Color) = (0.02,0.18,0.29,1)
        _Shallow("Shallow", Color) = (0.03,0.42,0.53,1)
        _Foam("Light", Color) = (0.35,0.87,0.90,1)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Attributes { float4 positionOS:POSITION; float2 uv:TEXCOORD0; float4 color:COLOR; };
            struct Varyings { float4 positionCS:SV_POSITION; float2 uv:TEXCOORD0; float4 color:COLOR; };
            CBUFFER_START(UnityPerMaterial)
            float4 _Deep, _Shallow, _Foam;
            CBUFFER_END
            Varyings vert(Attributes v) { Varyings o; o.positionCS=TransformObjectToHClip(v.positionOS.xyz); o.uv=v.uv; o.color=v.color; return o; }
            float field(float2 p,float t)
            {
                return sin(p.x*1.6+sin(p.y*1.8+t*.22)*1.8+t*.24)
                    + sin(p.y*2.1+cos(p.x*1.3-t*.17)*1.5-t*.19);
            }
            half4 frag(Varyings i):SV_Target
            {
                float2 uv=i.uv, p=uv*float2(16,9);
                float t=_Time.y;
                float f=field(p,t);
                float caustic=pow(saturate(1-abs(f)*2.4),5);
                float f2=field(p*1.7+3,t*.8);
                float fine=pow(saturate(1-abs(f2)*3.0),7);
                float broad=.5+.5*sin(p.x*.23+p.y*.35+t*.14);
                float3 col=lerp(_Deep.rgb,_Shallow.rgb,.35+broad*.55);
                col+=_Foam.rgb*(caustic*.065+fine*.03);
                float vignette=saturate(1-length((uv-.5)*float2(.8,1))*.55);
                return half4(col*vignette,1)*i.color;
            }
            ENDHLSL
        }
    }
}
