Shader "Galecut/Relic"
{
    Properties
    {
        _MainTex ("Radiance RGB, coverage A", 2D) = "black" {}
        _Gain ("Emission", Range(0, 5)) = 1.7
        _Coverage ("Use Texture Coverage", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
        GrabPass { "_GalecutBackground" }
        Pass
        {
            Cull Off
            ZWrite On
            ZTest LEqual
            Blend One OneMinusSrcAlpha
            ColorMask RGB
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex, _GalecutBackground;
            half _Gain, _Coverage;
            struct vIn
            {
                float4 vertex : POSITION;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };
            struct vOut
            {
                float4 pos : SV_POSITION;
                float4 screen : TEXCOORD1;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };
            vOut vert(vIn v)
            {
                vOut o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.screen=ComputeGrabScreenPos(o.pos);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }
            half4 frag(vOut i) : SV_Target
            {
                half4 t=tex2D(_MainTex,i.uv);
                half3 energy=pow(t.rgb,2.2h)*_Gain*i.color.rgb;
                #if defined(UNITY_COLORSPACE_GAMMA)
                    energy=LinearToGammaSpace(energy);
                #endif
                float2 sc=i.screen.xy/i.screen.w;
                float2 delta=(1-t.a)*.009*float2(sin(i.uv.y*17),cos(i.uv.y*24));
                energy+=tex2D(_GalecutBackground,sc+delta).rgb*(1-t.a);
                return half4(energy,1)*i.color.a;
            }
            ENDCG
        }
    }
    Fallback Off
}
