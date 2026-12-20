Shader "Rillburst/Projectile"
{
    Properties
    {
        _MainTex ("Flow map", 2D) = "black" {}
        [HideInInspector] _Phase ("Phase",Float) = 0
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
            float _Phase;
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
                float3 normal : TEXCOORD1;
                float3 view : TEXCOORD2;
                half4 color : COLOR;
                float2 uv : TEXCOORD0;
            };
            vOut vert(vIn v)
            {
                vOut o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.normal = UnityObjectToWorldNormal(v.normal);
                o.view = UnityWorldSpaceViewDir(mul(unity_ObjectToWorld,v.vertex).xyz);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }
            half4 frag(vOut i) : SV_Target
            {
                float3 n = normalize(i.normal);
                float3 viewDir = normalize(i.view);
                float f = dot(n,viewDir);
                clip(f-.0001);
                float2 uv = i.uv;
                float t = _Phase;
                float4 ripple = tex2D(_MainTex,uv+float2(.6,.9)*t);
                float4 ray = tex2D(_MainTex,uv*float2(2.0,1.0)+float2(-.54,.73)*t+.086*ripple.rg);
                float crest = pow(max(0.0,1.0-abs(.47-ray.r)*8.1),2.0);
                float edge = pow(1.0-f,1.7);
                float shine = pow(max(0.0,dot(n,normalize(viewDir+float3(-.42,.83,-.31)))),38.0);
                float depth = smoothstep(.18,.77,.48-.37*n.y+.32*(ripple.r-.5));
                float3 energy = lerp(float3(.001,.032,.22),float3(.024,.79,1.51),depth);
                energy += float3(.31,.82,1.04)*(.5*crest+.19*ray.b);
                energy += float3(1.2,2.2,3.1)*edge+float3(2.7,3.2,3.1)*shine;
                energy *= _Gain;
                #if defined(UNITY_COLORSPACE_GAMMA)
                    energy = LinearToGammaSpace(energy);
                #endif
                return half4(energy*i.color.rgb,1)*i.color.a;
            }
            ENDCG
        }
    }
    Fallback Off
}
