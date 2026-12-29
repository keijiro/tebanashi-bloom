Shader "Hidden/Bloom/Sky"
{
HLSLINCLUDE

#include_with_pragmas "World.hlsl"

float3 _SunDirection;
float _Rays;

void VertSky(float3 position : POSITION,
             out float4 clip : SV_Position, out float3 direction : TEXCOORD0)
{
    clip = TransformObjectToHClip(position);
    direction = position;
}

float4 FragSky(float4 position : SV_Position, float3 direction : TEXCOORD0) : SV_Target
{
    // Cut the sky into dots, too. Smooth rays would belong to another film.
    float3 ray = normalize(direction);
    float3 dot_ = normalize(floor(ray * 110) + .5);
    float3 color = Sky(ray);

    float3 side = normalize(cross(_SunDirection, float3(0, 1, 0)));
    float3 up = cross(side, _SunDirection);
    float2 p = float2(dot(dot_, side), dot(dot_, up));
    float turn = frac(atan2(p.y, p.x) / TWO_PI * 14 + _Beat * .06);
    float near = saturate(dot(dot_, _SunDirection) * .5 + .5);
    color = lerp(color, 1, step(.5, turn) * _Rays * (.1 + .3 * near * near));

    float disc = length(p) + (dot(dot_, _SunDirection) < 0 ? 9 : 0);
    if (disc < .115) color = float3(1, .8, .3) * 1.15;
    if (disc < .095) color = float3(1, .93, .62) * 1.35;
    return float4(color, 1);
}

ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "Queue" = "Background" "PreviewType" = "Skybox" }
        Cull Off ZWrite Off

        Pass
        {
            Name "Sky"
            HLSLPROGRAM
            #pragma vertex VertSky
            #pragma fragment FragSky
            ENDHLSL
        }
    }
}
