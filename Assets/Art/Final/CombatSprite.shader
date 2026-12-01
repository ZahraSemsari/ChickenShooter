Shader "ChickenShooter/CombatSprite"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Flash ("Flash", Range(0,1)) = 0
        _Glow ("Glow", Float) = 1
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float _Flash, _Glow;
            struct Vertex { float4 pos : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
            struct Pixel { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
            Pixel vert(Vertex v) { Pixel o; o.pos = UnityObjectToClipPos(v.pos); o.uv = v.uv; o.color = v.color; return o; }
            float4 frag(Pixel i) : SV_Target
            {
                float4 c = tex2D(_MainTex, i.uv) * i.color;
                return float4(lerp(c.rgb * _Glow, float3(1,1,1), _Flash), c.a);
            }
            ENDCG
        }
    }
}
