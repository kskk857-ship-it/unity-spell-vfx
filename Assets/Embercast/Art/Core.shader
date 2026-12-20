Shader "Embercast/Projectile"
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
                float4 swirl = tex2D(_MainTex,uv+float2(.32,-.73)*t);
                float4 plume = tex2D(_MainTex,uv*float2(2.0,1.6)+float2(-.21,1.23)*t+.125*swirl.rg);
                float2 cap = float2(cos(uv.x*6.283185),sin(uv.x*6.283185))*sin(uv.y*3.141593);
                float cover = smoothstep(.30,.46,abs(uv.y-.5));
                swirl = lerp(swirl,tex2D(_MainTex,cap*.66+float2(.23,.91)*t),cover);
                plume = lerp(plume,tex2D(_MainTex,cap*.94+float2(-.39,.65)*t),cover);
                float heat = .59*swirl.r+.26*plume.g+.15*swirl.a;
                float vein = pow(max(0.0,1.0-abs(.5-plume.r)*6.0),3.0);
                float3 energy = lerp(float3(.87,.016,.001),float3(2.7,.52,.011),smoothstep(.21,.55,heat));
                energy += float3(2.2,1.44,.38)*(smoothstep(.48,.81,heat)+vein*.43);
                energy += float3(2.4,1.76,.42)*pow(1.0-f,2.0);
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
