Shader "Hidden/Bloom/Voxel"
{
    Properties
    {
        _Decal("Decal", 2D) = "white" {}
        _Wave("Wave that raises it", Float) = 0
        _Print("Type", Float) = 0
    }

HLSLINCLUDE

#include_with_pragmas "World.hlsl"

TEXTURE2D(_Decal);

CBUFFER_START(UnityPerMaterial)
float _Wave, _Print;
CBUFFER_END

// Tiles of the map carry their own root and kind; everything else stands on
// its origin. A kind below zero is water, 2 is solid ground, 3 is a meadow.
float3 Place(float3 position, float4 root)
{
    float3 world = TransformObjectToWorld(position);
    if (_Print > 0) return world;
    if (_Wave > 0)
    {
        float3 origin = TransformObjectToWorld(root.xyz);
        float3 size = Grow(origin, _Wave == 1 ? _Rise : _Blossom);
        // What stands on the ground dances to the kick.
        if (root.w >= 0 && root.w < 2) size *= 1 + _Hop * float3(-.6, 1, -.6);
        world = origin + (world - origin) * size;
        if (root.w < 0) world.y += .35 * sin(_Beat * 1.57 + 40 * Hash(origin.xz).x);
    }
    return Curve(world);
}

void VertVoxel(float3 position : POSITION, float3 normal : NORMAL, float4 color : COLOR,
               float2 uv : TEXCOORD0, float4 root : TEXCOORD1,
               out float4 clip : SV_Position, out float3 outNormal : NORMAL, out float4 ink : COLOR,
               out float2 texCoord : TEXCOORD0, out float3 world : TEXCOORD1, out float3 dots : TEXCOORD2,
               out float3 side : TEXCOORD3)
{
    world = Place(position, root);
    clip = TransformWorldToHClip(world);
    outNormal = TransformObjectToWorldNormal(normal);
    side = normal;
    dots = position;
    texCoord = uv;
    ink = float4(SRGBToLinear(color.rgb), color.a);

    if (root.w > 2.5)
    {
        // The meadow takes on the colors of what grows there.
        float3 origin = TransformObjectToWorld(root.xyz);
        float3 petal = lerp(float3(1, .16, .4), float3(1, .55, .75), Hash(origin.zx).x);
        ink.rgb = lerp(ink.rgb, petal, saturate(Grow(origin, _Blossom)) * step(.35, Hash(origin.xz).y));
    }
}

float4 FragVoxel(float4 position : SV_Position, float3 normal : NORMAL, float4 ink : COLOR,
                 float2 texCoord : TEXCOORD0, float3 world : TEXCOORD1, float3 dots : TEXCOORD2,
                 float3 side : TEXCOORD3) : SV_Target
{
    float4 decal = SAMPLE_TEXTURE2D(_Decal, sampler_PointClamp, texCoord);
    clip(decal.a - .5);
    float3 color = ink.rgb * decal.rgb;
    // Type is lit from the front only, whatever the weather.
    if (_Print > 0) return float4(color * (side.z < -.5 ? 1 : side.y > .5 ? .8 : .55), 1);
    float3 lit = Shade(color, normalize(normal), ink.a, world);
    lit *= 1 - .16 * Seam(dots, side);
    return float4(Fade(lit, world), 1);
}

void VertShadow(float3 position : POSITION, float3 normal : NORMAL, float4 root : TEXCOORD1,
                out float4 clip : SV_Position)
{
    clip = ShadowClip(Place(position, root), TransformObjectToWorldNormal(normal));
}

void VertDepth(float3 position : POSITION, float4 root : TEXCOORD1, out float4 clip : SV_Position)
{
    clip = TransformWorldToHClip(Place(position, root));
}

float4 FragDepth(float4 position : SV_Position) : SV_Target
{
    return position.z;
}

ENDHLSL

    SubShader
    {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" }

        Pass
        {
            Name "Forward"
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex VertVoxel
            #pragma fragment FragVoxel
            ENDHLSL
        }

        Pass
        {
            Name "Shadow"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex VertShadow
            #pragma fragment FragDepth
            ENDHLSL
        }

        Pass
        {
            Name "Depth"
            Tags { "LightMode" = "DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma vertex VertDepth
            #pragma fragment FragDepth
            ENDHLSL
        }
    }
}
