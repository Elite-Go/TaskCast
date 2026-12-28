// 아래에 그려진 낚시터에 시간대의 빛을 곱한다. 창의 투명도는 건드리지 않는다.
Shader "TaskCast/TimeLight"
{
    Properties { _MainTex ("Light", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" }
        Cull Off ZWrite Off ZTest Always
        Blend DstColor SrcColor // 결과 = 2 * 빛 * 바탕. 그래서 1보다 밝게도 할 수 있다
        ColorMask RGB
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f vert(appdata_base v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord; return o; }
            fixed4 frag(v2f i) : SV_Target
            {
                // 그림에는 sRGB 값에 곱할 배율이 200배로 들어 있고, 섞기는 선형 공간에서 일어난다.
                float3 m = tex2D(_MainTex, i.uv).rgb * (255.0 / 200.0);
                return fixed4(pow(m, 2.2) * 0.5, 1);
            }
            ENDCG
        }
    }
}
