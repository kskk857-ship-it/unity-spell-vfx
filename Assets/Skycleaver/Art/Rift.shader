Shader "Skycleaver/Space Rift" {
    Properties { _MainTex("Unused",2D)="black"{} }
    SubShader {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        GrabPass { "_SkycleaverScene" }
        Pass {
            ZWrite Off
            Cull Off
            ZTest LEqual
            ColorMask RGB
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _SkycleaverScene;
            struct InputData { float4 pos:POSITION; float2 uv:TEXCOORD0; half4 tint:COLOR; };
            struct PixelData { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float4 sc:TEXCOORD1; half4 tint:COLOR; };
            PixelData vert(InputData i) {
                PixelData o;
                o.pos=UnityObjectToClipPos(i.pos);
                o.sc=ComputeGrabScreenPos(o.pos);
                o.uv=i.uv;
                o.tint=i.tint;
                return o;
            }
            half4 frag(PixelData i):SV_Target {
                float w=abs(i.uv.y-.5);
                float mask=(1-smoothstep(.26,.49,w))*(1-smoothstep(.29,.49,abs(i.uv.x-.5)));
                float2 off=sign(i.uv.y-.5)*float2(.071,-.036)*i.tint.a*mask;
                #if UNITY_UV_STARTS_AT_TOP
                off.y=-off.y;
                #endif
                float3 c=tex2D(_SkycleaverScene,clamp(i.sc.xy/i.sc.w+off,.001,.999)).rgb;
                c+=float3(1,.39,.037)*max(0,1-w*30)*mask*i.tint.a;
                return half4(c,1);
            }
            ENDCG
        }
    }
    Fallback Off
}
