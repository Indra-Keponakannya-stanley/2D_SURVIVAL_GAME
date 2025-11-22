Shader "Custom/DitherTransparency"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _DitherScale ("Dither Scale", Float) = 1.0
        _Transparency ("Transparency", Range(0,1)) = 0.5
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Transparent" }
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float4 screenPos : TEXCOORD1;
            };

            sampler2D _MainTex;
            float4 _MainTex_ST;
            float _DitherScale;
            float _Transparency;

            float dither(float2 pos) {
                float ditherPattern[16] = {
                    0, 8, 2, 10,
                    12, 4, 14, 6,
                    3, 11, 1, 9,
                    15, 7, 13, 5
                };
                
                int x = fmod(pos.x, 4);
                int y = fmod(pos.y, 4);
                return ditherPattern[x + y * 4] / 16.0;
            }

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.screenPos = ComputeScreenPos(o.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv);
                
                float2 screenPos = i.screenPos.xy / i.screenPos.w * _ScreenParams.xy * _DitherScale;
                
                float ditherValue = dither(screenPos);
                if (ditherValue > _Transparency) {
                    discard;
                }
                
                return col;
            }
            ENDCG
        }
    }
}