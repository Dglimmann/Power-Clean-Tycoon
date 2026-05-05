Shader "Custom/CleanReveal"
{
    Properties
    {
        _MainTex ("Sprite Texture", 2D) = "white" {}
        _DirtTex ("Dirt Overlay", 2D) = "black" {}
        _MaskTex ("Mask", 2D) = "black" {}
    }

    SubShader
    {
        Tags
        {
            "Queue"="Transparent"
            "RenderType"="Transparent"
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

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };

            sampler2D _MainTex;
            sampler2D _DirtTex;
            sampler2D _MaskTex;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target
            {
                fixed4 clean = tex2D(_MainTex, i.uv);
                fixed4 dirt  = tex2D(_DirtTex, i.uv);
                fixed4 mask  = tex2D(_MaskTex, i.uv);

                float dirtAlpha = dirt.a * (1.0 - mask.r);

                fixed4 result = clean;
                result.rgb = lerp(clean.rgb, dirt.rgb, dirtAlpha);
                result.a = clean.a;

                return result * i.color;
            }
            ENDCG
        }
    }
}