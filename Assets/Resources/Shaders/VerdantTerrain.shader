Shader "Verdant/Terrain"
{
    Properties
    {
        _MainTex ("Splat", 2D) = "white" {}
        _DetailTex ("Detail", 2D) = "gray" {}
        _BumpMap ("Normal", 2D) = "bump" {}
        _DetailScale ("Detail Scale", Float) = 90
        _BumpStrength ("Bump Strength", Float) = 1
        _Color ("Tint", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 300
        Cull Off

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows
        #pragma target 3.5

        sampler2D _MainTex;
        sampler2D _DetailTex;
        sampler2D _BumpMap;
        float _DetailScale;
        float _BumpStrength;
        fixed4 _Color;

        struct Input
        {
            float2 uv_MainTex;
            float2 uv_DetailTex;
            float2 uv_BumpMap;
        };

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            float3 splat = tex2D(_MainTex, IN.uv_MainTex).rgb;
            float detail = tex2D(_DetailTex, IN.uv_DetailTex * _DetailScale).r;
            float coarse = tex2D(_DetailTex, IN.uv_DetailTex * 7.0).r;

            float3 c = splat * lerp(0.78, 1.22, detail) * lerp(0.92, 1.06, coarse);
            o.Albedo = c * _Color.rgb;

            float3 n = UnpackNormal(tex2D(_BumpMap, IN.uv_BumpMap));
            n.xy *= _BumpStrength;
            o.Normal = normalize(n);

            o.Smoothness = 0.06 + detail * 0.06;
            o.Metallic = 0.0;
            o.Alpha = 1.0;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
