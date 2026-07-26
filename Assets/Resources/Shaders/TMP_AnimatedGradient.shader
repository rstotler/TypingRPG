Shader "TextMeshPro/Animated Gradient"
{
    Properties
    {
        _MainTex   ("Font Atlas", 2D)    = "white" {}
        _FaceColor ("Face Color", Color) = (1, 1, 1, 1)

        _GradientTex    ("Gradient Texture", 2D)   = "white" {}
        _GradientSpeed  ("Gradient Speed", Float)  = 1
        _GradientScale  ("Gradient Scale", Float)  = 0.1
        _GradientOffset ("Gradient Offset", Float) = 0
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
        }

        Lighting Off
        ZWrite Off
        Cull Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            sampler2D _MainTex;
            sampler2D _GradientTex;

            float4 _FaceColor;

            float _GradientSpeed;
            float _GradientScale;
            float _GradientOffset;

            float _FaceDilate;
            float _OutlineSoftness;
            float _ScaleRatioA;

            float4 _MainTex_TexelSize;

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                float objX : TEXCOORD1;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                o.objX = v.vertex.x;

                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 fontSample = tex2D(_MainTex, i.uv);

                float distance = fontSample.a;
                float sd = (distance - 0.5) * _GradientScale;
                float width = fwidth(sd);
                float alpha = saturate(sd / (width * 0.75) + 0.5) * i.color.a;

                float gradientU =
                    frac(i.uv.x * _GradientScale +
                         _Time.y * _GradientSpeed +
                         _GradientOffset);

                fixed4 gradientColor =
                    tex2D(_GradientTex, float2(gradientU, 0.5));

                float mask = i.color.r;

                fixed4 finalColor =
                    lerp(_FaceColor, gradientColor, mask);

                finalColor.a *= alpha;

                return finalColor;
            }
            ENDCG
        }
    }
}
