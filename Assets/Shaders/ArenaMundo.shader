// Shader leve para celular com coordenadas de textura em espaço de mundo.
// A textura fica sempre proporcional ao tamanho real do objeto: muros de qualquer
// comprimento ou altura mantêm tijolos do mesmo tamanho (e o chão, a grama).
// _Escala.xy = metros cobertos por uma repetição da textura (horizontal, vertical).
Shader "ArenaMira/Mundo (tijolo e grama)"
{
    Properties
    {
        _Color ("Cor", Color) = (1,1,1,1)
        _MainTex ("Textura", 2D) = "white" {}
        _Escala ("Metros por repeticao (X = horizontal, Y = vertical)", Vector) = (1,1,0,0)
    }

    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 150

        CGPROGRAM
        #pragma surface surf Lambert noforwardadd
        #pragma target 3.0

        sampler2D _MainTex;
        fixed4 _Color;
        float4 _Escala;

        struct Input
        {
            float3 worldPos;
            float3 worldNormal;
        };

        void surf (Input IN, inout SurfaceOutput o)
        {
            float3 n = abs(IN.worldNormal);
            float2 uv;
            if (n.y >= n.x && n.y >= n.z)
                uv = IN.worldPos.xz;          // faces horizontais (chão, topo do muro)
            else if (n.x >= n.z)
                uv = IN.worldPos.zy;          // faces voltadas para X
            else
                uv = IN.worldPos.xy;          // faces voltadas para Z

            uv /= max(_Escala.xy, 0.001);
            fixed4 c = tex2D(_MainTex, uv) * _Color;
            o.Albedo = c.rgb;
            o.Alpha = 1;
        }
        ENDCG
    }

    FallBack "Legacy Shaders/VertexLit"
}
