Shader "Custom/BrushShader"
{
    Properties
    {
        _MainTex ("Source Mask", 2D) = "white" {}
    }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always

        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment frag
            #include "UnityCG.cginc"

            sampler2D _MainTex;
            float4 _BrushStart;
            float4 _BrushEnd;
            float _BrushRadius;
            float _BrushStrength;
            float _BrushSoftness;
            float _BrushDistanceStrength;

            float4 frag (v2f_img i) : SV_Target
            {
                float current = tex2D(_MainTex, i.uv).r;

                float2 A = _BrushStart.xy;
                float2 B = _BrushEnd.xy;
                float2 P = i.uv;

                float2 AB = B - A;
                float2 AP = P - A;

                // Hortumun bu karede katettiği yolun uzunluğu (UV birimi)
                float len = length(AB);

                // P'nin AB doğrusu üzerindeki adresi (kırpılmamış ham t)
                float t = dot(AP, AB) / max(dot(AB, AB), 0.000001);

                // Dik ayak ve P'nin doğruya dik uzaklığı (h)
                float2 foot = lerp(A, B, t);
                float h = distance(P, foot);

                // Turuncu kısmın yarı uzunluğu (c). P çok uzaktaysa 0
                float c = sqrt(max(_BrushRadius * _BrushRadius - h * h, 0));

                // Aynı yarı uzunluk, yolun oranı (t birimi) cinsinden
                float ct = c / max(len, 0.001);

                // Turuncu kısmın gri yolla kesişimi (yeşil kısım)
                float start = max(t - ct, 0);
                float end = min(t + ct, 1);
                float overlap = max(end - start, 0);

                // Yumuşak kenar: yolun ortası tam güç, kenarlara doğru azalır
                float edge = smoothstep(0, _BrushSoftness, 1 - h / _BrushRadius);

                // Silinecek miktar = (zaman payı + mesafe payı) × yeşil kısım × kenar
                float amount = (_BrushStrength + _BrushDistanceStrength * len) * overlap * edge;

                float result = saturate(current - amount);
                return float4(result, result, result, 1);
            }
            ENDCG
        }
    }
}