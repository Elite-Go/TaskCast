// 뒤에 있는 것에 빛만 더한다. 투명도를 바꾸지 않아 바탕화면 위에서도 빛무리처럼 보인다.
Shader "TaskCast/Glow"
{
    Properties { _MainTex ("Sprite", 2D) = "black" {} }
    SubShader
    {
        Tags { "Queue"="Transparent" }
        Cull Off ZWrite Off
        Blend One One, Zero One
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            v2f vert(appdata_base v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.texcoord; return o; }
            fixed4 frag(v2f i) : SV_Target { return tex2D(_MainTex, i.uv); }
            ENDCG
        }
    }
}
