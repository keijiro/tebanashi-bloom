Shader "Hidden/Bloom/Mount"
{
    Properties
    {
        _MainTex("Drawing", 2D) = "black" {}
    }

HLSLINCLUDE

#include "UnityCG.cginc"

sampler2D _MainTex, _Plate;

void VertMount(float4 position : POSITION, float2 uv : TEXCOORD0,
               out float4 clip : SV_Position, out float2 texCoord : TEXCOORD0)
{
    clip = UnityObjectToClipPos(position);
    texCoord = uv;
}

// Lays the drawing over the photograph. Where the paper was cut away, the
// world shows.
float4 FragMount(float4 position : SV_Position, float2 uv : TEXCOORD0) : SV_Target
{
    float4 drawing = tex2D(_MainTex, uv);
    return float4(lerp(tex2D(_Plate, uv).rgb, drawing.rgb, drawing.a), 1);
}

ENDHLSL

    SubShader
    {
        Cull Off ZTest Always ZWrite Off

        Pass
        {
            Name "Mount"
            HLSLPROGRAM
            #pragma vertex VertMount
            #pragma fragment FragMount
            ENDHLSL
        }
    }
}
