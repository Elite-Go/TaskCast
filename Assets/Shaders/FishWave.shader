// 물속 물고기의 실루엣. 그림의 색은 쓰지 않고, 세로 열을 정수 픽셀만큼 위아래로 민다. 오른쪽이 머리라 꼬리만 크게 움직인다.
Shader "TaskCast/FishWave"
{
    Properties { _MainTex ("Sprite", 2D) = "white" {} _Tint ("실루엣 색", Color) = (0.04, 0.06, 0.16, 0.8) _Rect ("텍스처 안의 자리 (픽셀)", Vector) = (0, 0, 20, 12) }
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
            fixed4 _Tint;
            float4 _Rect;
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f vert(appdata_full v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord; return o; }
            fixed4 frag(v2f i) : SV_Target
            {
                float x = floor(i.uv.x * _MainTex_TexelSize.z - _Rect.x);
                float shift = round((1.3 - 0.9 * x / _Rect.z) * sin(x * 0.35 + _Time.y * 5 + _Rect.z));
                float a = tex2D(_MainTex, i.uv + float2(0, shift * _MainTex_TexelSize.y)).a * _Tint.a;
                return fixed4(_Tint.rgb * a, a);
            }
            ENDCG
        }
    }
}
