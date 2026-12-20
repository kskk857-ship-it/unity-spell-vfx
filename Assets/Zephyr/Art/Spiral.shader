Shader "Zephyr/Spiral Flow"
{
    Properties
    {
        _MainTex ("Flow data RGBA", 2D) = "black" {}
        _Gain ("Emission", Range(0, 5)) = 1.7
        _Shell ("Outer Veil", Float) = 0
        [HideInInspector] _Phase ("Time", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" }
        Pass
        {
            Cull Off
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
            float _Gain, _Shell, _Phase;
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
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }
            half4 frag(vOut i) : SV_Target
            {
                float2 uv = i.uv;
                float shell = _Shell;
                float t = _Phase;
                float u = uv.x;
                float v = uv.y;
                float drift = .74 - .16 * shell;
                float2 broad = float2(u-drift*t, v*1.45-.28*t);
                float4 whirl = tex2D(_MainTex, broad);
                float2 gust = float2(2.0*u-1.06*t, v*2.9-u+.29*t);
                float bend = .073*(whirl.r-.5)+.019*(whirl.g-.5);
                float4 grain = tex2D(_MainTex, gust+float2(.087*whirl.g,bend));
                float4 fine = tex2D(_MainTex, float2(3.0*u-1.71*t,v*4.87-u+.135*t+bend*.67+.025*grain.r));
                float plume = .39*whirl.r + .24*grain.g + .37*grain.b;
                float streak = .49*grain.b + .25*fine.b + .26*fine.a;
                float breakup = .49*grain.r+.34*whirl.g+.17*fine.g;
                float hp = v+.24*(.53-breakup);
                float edge = smoothstep(.0,.066,v)*(1.0-smoothstep(.68,.985,hp))*(1.0-smoothstep(.94,1.0,v));
                float density = smoothstep(.13+.21*shell,.77+.075*shell,plume+.15*(streak-.5));
                float mask = edge*density*(.86-.42*shell);
                float light = smoothstep(.29,.85,streak+.38*(breakup-.46));
                float glow = smoothstep(.66,.88,streak+.25*(grain.a-.5))*(.23+plume);
                float3 hue = lerp(float3(.018,.038,.115),float3(.034,.47,.62),light);
                hue = lerp(hue,float3(.15,.90,.71),light*whirl.r);
                float3 energy = hue*mask + edge*(float3(.64,1.47,1.3)*glow+float3(.05,.18,.17)*light*light)*density;
                energy *= _Gain/1.7;
                #if defined(UNITY_COLORSPACE_GAMMA)
                    energy = LinearToGammaSpace(energy)*sqrt(saturate(mask+.12));
                #endif
                return half4(energy,mask)*i.color.a;
            }
            ENDCG
        }
    }
    Fallback Off
}
