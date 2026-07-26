Shader "FX/ScreenWipeSquare"
{
    Properties
    {
        _Progress ("Progress", Range(0, 1)) = 1
        _Color ("Color", Color) = (0, 0, 0, 1)
        _MainTex ("Sprite Texture", 2D) = "white" {}
    }

    SubShader
    {
        Tags 
        { 
            "Queue"="Transparent"
            "RenderType"="Transparent"
            "IgnoreProjector"="True"
            "CanUseSpriteAtlas"="True"
        }

        Blend SrcAlpha OneMinusSrcAlpha
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
            };

            float _Progress;
            float4 _Color;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            float SquareDistance(float2 uv)
            {
                float2 centered = uv * 2.0 - 1.0;
                return max(abs(centered.x), abs(centered.y));
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float dist = SquareDistance(i.uv);
                float edge = _Progress;
                float alpha = step(edge, dist);

                return float4(_Color.rgb, alpha);
            }
            ENDCG
        }
    }
}