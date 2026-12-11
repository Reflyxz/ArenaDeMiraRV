// Shader leve para celular (Lambert, 1 luz direcional, sem luzes adicionais por pixel).
// Cor + textura opcional + emissão (usada no efeito de piscar dos alvos e no projétil).
Shader "ArenaMira/Difuso Movel"
{
    Properties
    {
        _Color ("Cor", Color) = (1,1,1,1)
        _MainTex ("Textura", 2D) = "white" {}
        [HDR] _EmissionColor ("Emissao", Color) = (0,0,0,1)
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 150

        CGPROGRAM
        #pragma surface surf Lambert noforwardadd
        #pragma target 2.0

        sampler2D _MainTex;
        fixed4 _Color;
        fixed4 _EmissionColor;

        struct Input
        {
            float2 uv_MainTex;
        };

        void surf (Input IN, inout SurfaceOutput o)
        {
            fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
            o.Albedo = c.rgb;
            o.Emission = _EmissionColor.rgb;
            o.Alpha = 1;
        }
        ENDCG
    }

    FallBack "Legacy Shaders/VertexLit"
}
