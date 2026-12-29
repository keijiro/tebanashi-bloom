#ifndef BLOOM_WORLD_INCLUDED
#define BLOOM_WORLD_INCLUDED

#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
#pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH

#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

float3 _Eye;
float _Beat, _Bend, _Haze, _Hop;
float4 _Rise, _Blossom;     // Center on the map, radius and softness of a wave
float3 _SkyTop, _SkyMiddle, _SkyLow;
float3 _FromAbove, _FromBelow;

float3 _LightDirection;     // Set by the shadow pass

float3 Hash(float2 p)
{
    float3 q = frac(p.xyx * float3(.1031, .1030, .0973));
    q += dot(q, q.yxz + 33.33);
    return frac((q.xxy + q.yzz) * q.zyx);
}

float3 Sky(float3 direction)
{
    float3 color = lerp(_SkyMiddle, _SkyTop, smoothstep(.02, .62, direction.y));
    return lerp(_SkyLow, color, smoothstep(-.1, .2, direction.y));
}

// The land falls away with distance, as on a very small planet.
float3 Curve(float3 world)
{
    float2 d = world.xz - _Eye.xz;
    world.y -= dot(d, d) * _Bend;
    return world;
}

// From nothing to full size as a wave passes, a little too far at first
float Grow(float3 root, float4 wave)
{
    float t = saturate((wave.z - distance(root.xz, wave.xy)) / wave.w) - 1;
    return t <= -1 ? 0 : 1 + t * t * (2.7 * t + 1.7);
}

float4 ShadowClip(float3 world, float3 normal)
{
    float4 clip = TransformWorldToHClip(ApplyShadowBias(world, normal, _LightDirection));
    return ApplyShadowClamping(clip);
}

// Flat inks, one sun, and a shade that leans to violet instead of gray
float3 Shade(float3 ink, float3 normal, float corner, float3 world)
{
    Light sun = GetMainLight(TransformWorldToShadowCoord(world), world, 1);
    float direct = saturate(dot(normal, sun.direction)) * sun.shadowAttenuation;
    float3 ambient = lerp(_FromBelow, _FromAbove, normal.y * .5 + .5) * corner;
    return ink * (ambient + sun.color * direct * lerp(1, corner, .5));
}

float3 Fade(float3 color, float3 world)
{
    float3 ray = world - _Eye;
    float d = length(ray) * _Haze;
    float3 air = Sky(float3(ray.x, max(ray.y, 0), ray.z) / max(length(ray), 1e-3));
    return lerp(color, air, 1 - exp(-d * d));
}

// Seams between the dots. They dissolve before they get finer than a pixel.
float Seam(float3 dots, float3 normal)
{
    float3 plane = 1 - step(.5, abs(normal));
    float3 width = fwidth(dots) * plane;
    float3 edge = (abs(frac(dots) - .5) - .5) * plane - (1 - plane);
    float w = max(width.x, max(width.y, width.z));
    float line_ = smoothstep(-.09 - w, -.03, max(edge.x, max(edge.y, edge.z)));
    return line_ * saturate(1.3 - w * 3.2);
}

#endif
