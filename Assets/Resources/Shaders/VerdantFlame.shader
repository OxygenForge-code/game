Shader "Verdant/Flame"
{
    Properties
    {
        _Tint ("Tint", Color) = (1.0,0.62,0.26,1.0)
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Blend SrcAlpha One
        ZWrite Off
        Cull Off

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            fixed4 _Tint;

            struct appdata
            {
                float4 vertex : POSITION;
                float4 color : COLOR;
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float4 color : COLOR;
                float3 wp : TEXCOORD0;
            };

            v2f vert (appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.color = v.color;
                o.wp = mul(unity_ObjectToWorld, v.vertex).xyz;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float flick = 0.72 + 0.28 * sin(_Time.y * 11.0 + i.wp.y * 6.0)
                                   * sin(_Time.y * 7.3 + i.wp.x * 5.0);
                return fixed4(_Tint.rgb * i.color.rgb * flick, i.color.a * flick);
            }
            ENDCG
        }
    }
    FallBack Off
}
