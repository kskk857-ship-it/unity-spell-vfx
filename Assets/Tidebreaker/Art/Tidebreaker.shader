Shader "Tidebreaker/Emissive Particle"
{
    Properties
    {
        [HideInInspector] _Cull ("Cull", Float) = 0
        [PerRendererData] _Flow ("UV Offset", Float) = 0
        _MainTex ("Radiance RGB, coverage A", 2D) = "black" {}
        _Gain ("Emission", Range(0, 5)) = 1.7
        _Coverage ("Use Texture Coverage", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
        Pass
        {
            Cull [_Cull]
            ZWrite Off
            ZTest LEqual
            Blend One OneMinusSrcAlpha
            ColorMask RGB
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float _Flow;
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
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };
            vOut vert(vIn v)
            {
                vOut o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv-float2(0,_Flow);
                o.color = v.color;
                return o;
            }
            half4 frag(vOut i) : SV_Target
            {
                // Textures are data maps. Transparent texels retain emissive fringes.
                half4 t = tex2D(_MainTex, i.uv);
                half3 energy = saturate(t.rgb * i.color.rgb);
                #if defined(UNITY_COLORSPACE_GAMMA)
                    energy = energy * energy * sqrt(_Gain * 0.59h);
                #else
                    energy = pow(energy,2.2h) * _Gain;
                #endif
                return half4(energy, t.a * _Coverage) * i.color.a;
            }
            ENDCG
        }
    }
    Fallback Off
}
