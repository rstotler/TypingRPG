Shader "FX/ScreenWipeSplit"
{
    Properties
    {
        _Progress ("Progress", Range(0, 1)) = 1
        _Color ("Color", Color) = (0, 0, 0, 1)
        _Direction ("Direction (0=Vertical, 1=Horizontal)", Float) = 0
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
            float _Direction;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float dist;

                if(_Direction < 0.5) {
                    dist = abs(i.uv.x - 0.5);
                }
                else {
                    dist = abs(i.uv.y - 0.5);
                }

                dist *= 2.0;
                float alpha = step(_Progress, dist);

                return float4(_Color.rgb, alpha);
            }
            ENDCG
        }
    }
}