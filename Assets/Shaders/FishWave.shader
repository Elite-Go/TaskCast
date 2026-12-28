// 물고기의 세로 열을 정수 픽셀만큼 위아래로 민다. 오른쪽이 머리라 꼬리만 크게 움직인다.
Shader "TaskCast/FishWave"
{
    Properties { _MainTex ("Sprite", 2D) = "white" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" }
        Cull Off ZWrite Off ZTest Always
        Blend One OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float4 _MainTex_TexelSize;
            struct v2f { float4 pos : SV_POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; };
            v2f vert(appdata_full v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.color = v.color; o.uv = v.texcoord; return o; }
            fixed4 frag(v2f i) : SV_Target
            {
                float x = floor(i.uv.x * _MainTex_TexelSize.z);
                float shift = round((1.3 - 0.9 * i.uv.x) * sin(x * 0.35 + _Time.y * 5 + _MainTex_TexelSize.z));
                fixed4 c = tex2D(_MainTex, i.uv + float2(0, shift * _MainTex_TexelSize.y)) * i.color;
                c.rgb *= c.a;
                return c;
            }
            ENDCG
        }
    }
}
