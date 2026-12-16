Shader "Verdant/Foliage"
{
    Properties
    {
        _Color ("Tint", Color) = (1,1,1,1)
        _SwayAmount ("Sway Amount", Float) = 0.10
        _SwaySpeed ("Sway Speed", Float) = 1.2
        _Smoothness ("Smoothness", Range(0,1)) = 0.12
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" "Queue"="Geometry" }
        LOD 200
        Cull Off

        CGPROGRAM
        #pragma surface surf Standard fullforwardshadows vertex:vert addshadow
        #pragma target 3.0

        fixed4 _Color;
        float _SwayAmount;
        float _SwaySpeed;
        half _Smoothness;

        struct Input
        {
            float4 color : COLOR;
            float3 worldPos;
        };

        void vert (inout appdata_full v)
        {
            float3 wp = mul(unity_ObjectToWorld, v.vertex).xyz;
            float weight = v.color.a;
            float t = _Time.y * _SwaySpeed;
            float w = sin(t + wp.x * 0.12 + wp.z * 0.09) * 0.6
                    + sin(t * 1.7 + wp.z * 0.21) * 0.4;
            v.vertex.xyz += float3(w * _SwayAmount * weight, 0.0, w * _SwayAmount * 0.45 * weight);
        }

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            o.Albedo = IN.color.rgb * _Color.rgb;
            o.Smoothness = _Smoothness;
            o.Metallic = 0.0;
            o.Alpha = 1.0;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
