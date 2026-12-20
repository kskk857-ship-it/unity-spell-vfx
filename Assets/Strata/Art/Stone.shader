Shader "Strata/Fractured Stone"
{
    Properties
    {
        _MainTex ("Stone RGB, mineral mask A", 2D) = "white" {}
        _Gain ("Emission", Range(0,5)) = 1.7
        [Toggle] _Core ("Molten core", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Geometry" "IgnoreProjector"="True" "RenderType"="Opaque" }
        Pass
        {
            ZWrite On
            ZTest LEqual
            Cull Off
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            half _Gain, _Core;
            struct vIn
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };
            struct vOut
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 normal : TEXCOORD1;
                float3 view : TEXCOORD2;
                half2 mask : TEXCOORD3;
            };
            vOut vert(vIn v)
            {
                vOut o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.view = UnityWorldSpaceViewDir(mul(unity_ObjectToWorld,v.vertex).xyz);
                float tile = floor(v.uv.x*.25);
                o.uv = v.uv - float2(tile*4.0+1.0,0);
                o.mask = half2(tile*.01,v.color.a);
                return o;
            }
            half4 frag(vOut i) : SV_Target
            {
                half4 t = tex2D(_MainTex,i.uv);
                half3 n = normalize(i.normal);
                half3 rock = pow(saturate(t.rgb),2.2h);
                half3 sun = normalize(half3(.37,.86,-.52));
                half3 lighting = half3(.28,.30,.38) + half3(2.5,2.19,1.68)*saturate(dot(n,sun));
                half rim = pow(1.0h-saturate(dot(n,normalize(i.view))),3.0h);
                half3 c = rock * lighting + half3(.18,.144,.085)*rim;
                half heat = (pow(saturate(i.mask.x),2.8h)*1.39h+t.a*t.a*.56h)*i.mask.y;
                c += half3(2.95,1.11,.084)*heat*(_Gain/1.7h);
                if (_Core>.5h) c = rock*(4.0h*_Gain/1.7h)*i.mask.y;
                #if defined(UNITY_COLORSPACE_GAMMA)
                    c = LinearToGammaSpace(c);
                #endif
                return half4(c,1);
            }
            ENDCG
        }
    }
    Fallback Off
}
