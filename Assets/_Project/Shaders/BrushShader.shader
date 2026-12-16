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
            float4 _BrushUV;
            float _BrushRadius;
            float _BrushStrength;
            float _BrushSoftness;

            float4 frag (v2f_img i) : SV_Target
            {
                float current = tex2D(_MainTex, i.uv).r;

                float d = distance(i.uv, _BrushUV.xy);
                
                float falloff = smoothstep(0, _BrushSoftness, 1-d/_BrushRadius);
                
                float result = saturate(current - falloff * _BrushStrength);
                return float4(result, result, result, 1);
            }
            ENDCG
        }
    }
}