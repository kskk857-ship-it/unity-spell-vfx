Shader "Fulmen/Storm Cloud"
{
    Properties
    {
        _MainTex ("Scattering Atlas", 2D) = "black" {}
        _Gain ("Emission", Range(0, 5)) = 1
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
            half _Gain;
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
                // Particle RGB selects lightning, ambient underlighting, and atlas cell.
                float4 tint = i.color;
                float2 uv = i.uv;
                float index = floor(tint.b*3.0+.5);
                float2 offset = float2(index-2.0*floor(index*.5),floor(index*.5));
                float4 cloud = tex2D(_MainTex,(uv+offset)*.5);
                float flash = tint.r;
                float3 baseColor = float3(.004,.003,.015)*cloud.a + float3(.087,.097,.181)*cloud.r*cloud.r;
                float3 under = float3(.21,.029,.68)*(tint.g+.8*flash)*cloud.g;
                float3 edgeColor = float3(.77,.395,2.67)*cloud.b*cloud.b*flash;
                float3 energy = baseColor + under + edgeColor + float3(.074,.021,.21)*flash*flash*cloud.a;
                energy *= _Gain;
                #if defined(UNITY_COLORSPACE_GAMMA)
                    energy = LinearToGammaSpace(energy)*sqrt(saturate(cloud.a));
                #endif
                return half4(energy,cloud.a)*i.color.a;
            }
            ENDCG
        }
    }
    Fallback Off
}
