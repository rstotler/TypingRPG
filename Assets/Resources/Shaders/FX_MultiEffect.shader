Shader "FX/MultiEffect_Image"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _BaseColor ("Base Color", Color) = (1, 1, 1, 1)

        _ColorFlashEnabled ("Color Flash Enabled", Range(0, 1)) = 0
        _ColorFlashColor   ("Color Flash Color", Color) = (1, 1, 1, 1)
        _ColorFlashAlpha   ("Color Flash Alpha", Range(0, 1)) = 0

        _AlphaFadeAlpha   ("Alpha Fade Alpha", Range(0, 1)) = 1
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "IgnoreProjector"="True"
            "RenderType"="Transparent"
            "PreviewType"="Plane"
            "CanUseSpriteAtlas"="True"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex   : POSITION;
                float4 color    : COLOR;
                float2 uv       : TEXCOORD0;
            };

            struct v2f
            {
                float4 vertex   : SV_POSITION;
                fixed4 color    : COLOR;
                float2 uv       : TEXCOORD0;
            };

            sampler2D _MainTex;
            fixed4 _BaseColor;

            float _ColorFlashEnabled;
            fixed4 _ColorFlashColor;
            float _ColorFlashAlpha;
            float _AlphaFadeAlpha;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Sample sprite texture
                fixed4 tex = tex2D(_MainTex, i.uv);

                // Base color (sprite * tint * vertex color)
                fixed4 baseColor = tex * _BaseColor * i.color;

                // Flash mask (respects alpha)
                float flashMask = tex.a * _ColorFlashEnabled * _ColorFlashAlpha;

                // Blend flash over base color
                fixed3 finalRGB = lerp(
                    baseColor.rgb,
                    _ColorFlashColor.rgb,
                    flashMask
                );

                // Alpha Fade Effect
                float finalAlpha = baseColor.a * _AlphaFadeAlpha;

                return fixed4(finalRGB, finalAlpha);
            }
            ENDCG
        }
    }
}
