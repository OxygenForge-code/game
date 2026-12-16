Shader "Verdant/Water"
{
    Properties
    {
        _Color ("Water", Color) = (0.14,0.24,0.26,0.72)
        _Shininess ("Shininess", Range(0,1)) = 0.9
        _WaveHeight ("Wave Height", Float) = 0.035
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        LOD 200
        Cull Off

        CGPROGRAM
        #pragma surface surf Standard alpha:fade vertex:vert
        #pragma target 3.0

        fixed4 _Color;
        half _Shininess;
        float _WaveHeight;

        struct Input
        {
            float3 worldPos;
        };

        void vert (inout appdata_full v)
        {
            float3 wp = mul(unity_ObjectToWorld, v.vertex).xyz;
            v.vertex.y += sin(wp.x * 0.55 + _Time.y * 0.9) * _WaveHeight
                        + sin(wp.z * 0.70 - _Time.y * 0.7) * _WaveHeight * 0.8;
        }

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            float3 wp = IN.worldPos;
            float n1 = sin(wp.x * 1.7 + _Time.y * 1.3) + sin(wp.z * 2.1 - _Time.y * 1.1);
            float n2 = sin((wp.x + wp.z) * 1.1 + _Time.y * 0.7);
            o.Normal = normalize(float3(n1 * 0.035, 1.0, n2 * 0.035));
            o.Albedo = _Color.rgb;
            o.Smoothness = _Shininess;
            o.Metallic = 0.15;
            o.Alpha = _Color.a;
        }
        ENDCG
    }
    FallBack "Transparent/Diffuse"
}
