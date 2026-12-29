Shader "Hidden/Bloom/Wall"
{
HLSLINCLUDE

#include_with_pragmas "World.hlsl"

TEXTURE2D(_Sheet);
SAMPLER(sampler_PointMirror);

float4 _Grid;       // Dots of the sheet, the size of one in the world, and spare columns
float3 _Corner;     // Where the sheet begins: its center
float4 _Blow;       // Point of impact on the sheet, push of the knocks, seconds since the break
float _Solid;       // Zero looks exactly like the drawing.
float4 _Inks[8];

float3 Turn(float3 p, float3 axis, float angle)
{
    float s, c;
    sincos(angle, s, c);
    return p * c + cross(axis, p) * s + axis * dot(axis, p) * (1 - c);
}

// The wall comes apart in lumps: every dot goes with the nearest of a set of
// jittered points.
float2 Lump(float2 cell)
{
    const float Pitch = 11;
    float2 home = floor(cell / Pitch);
    float2 best = 0;
    float closest = 1e5;
    for (int i = 0; i < 9; i++)
    {
        float2 corner = home + float2(i % 3, i / 3) - 1;
        float2 p = floor((corner + .5 + (Hash(corner + 71).xy - .5) * .9) * Pitch);
        float d = dot(cell - p, cell - p);
        if (d < closest)
        {
            closest = d;
            best = p;
        }
    }
    return best;
}

// One cube per dot of the picture. Knocks push the lumps out of line; the
// shock wave lets them go from the point of impact outward, toward the
// camera and past it.
void Shatter(float2 cell, inout float3 offset, inout float3 normal, out float age, out float3 center)
{
    float2 lump = Lump(cell);
    float3 seed = Hash(cell);
    float3 rock = Hash(lump);
    float2 away = (lump - _Blow.xy) * _Grid.z;
    float reach = length(away);

    float push = _Blow.z * exp(-reach * reach * .03) * (.35 + 1.2 * rock.x);
    float3 local = float3((cell - lump) * _Grid.z * float2(1, -1), 0) * (1 - .13 * saturate(push * .6));
    float3 axis = normalize(rock.zxy - .5 + 1e-3);
    center = _Corner + float3((lump + .5 - _Grid.xy * .5) * _Grid.z * float2(1, -1), .5 * _Grid.z - push);
    offset *= _Grid.z;

    // The edges stay up, or nobody would believe there had been a wall.
    float ragged = reach + (rock.x - .5) * 2.4;
    age = ragged < 10.5 ? max(0, _Blow.w - ragged / 34) : 0;

    float2 direction = (away * float2(1, -1) + (rock.xy - .5) * 1.5) / (reach + .8);
    float3 speed = float3(direction * lerp(4, 17, rock.y) + float2(0, 5 * rock.z), -lerp(8, 52, pow(rock.z, 2.5)));
    center += speed * age + float3(0, -10, 0) * age * age;

    // Lumps tumble and crumble on the way.
    float angle = push * (rock.y - .5) * .5 + age * lerp(2, 8, rock.x) * (rock.y > .5 ? 1 : -1);
    center += Turn(local * (1 + age * .45 * seed.x), axis, angle) + (seed - .5) * 7 * age * age * age;
    angle += age * age * 9 * (seed.y - .5);
    offset = Turn(offset, axis, angle) * (1 + .6 * smoothstep(.15, .7, age));
    normal = Turn(normal, axis, angle);
}

void VertWall(float3 position : POSITION, float3 normal : NORMAL, float2 index : TEXCOORD0,
              out float4 clip : SV_Position, out float3 outNormal : NORMAL, out float3 ink : COLOR,
              out float3 world : TEXCOORD0, out float3 dots : TEXCOORD1, out float3 side : TEXCOORD2)
{
    float2 cell = index + float2(-_Grid.w, TransformObjectToWorld(float3(0, 0, 0)).y);
    float age;
    float3 center;
    side = normal;
    dots = position + .5;
    Shatter(cell, position, normal, age, center);
    world = center + position;
    clip = TransformWorldToHClip(world);
    outNormal = normal;

    ink = SAMPLE_TEXTURE2D_LOD(_Sheet, sampler_PointMirror, float2(cell.x + .5, _Grid.y - cell.y - .5) / _Grid.xy, 0).rgb;
    // The night comes down as confetti.
    float3 seed = Hash(cell + 9);
    ink = lerp(ink, _Inks[floor(seed.x * 7.99)].rgb, step(.4, seed.y) * smoothstep(.04, .4, age));
}

float4 FragWall(float4 position : SV_Position, float3 normal : NORMAL, float3 ink : COLOR,
                float3 world : TEXCOORD0, float3 dots : TEXCOORD1, float3 side : TEXCOORD2) : SV_Target
{
    float3 lit = Shade(ink, normalize(normal), 1, world) * (1 - .22 * Seam(dots, side));
    return float4(lerp(ink, lit, _Solid), 1);
}

void VertShadow(float3 position : POSITION, float3 normal : NORMAL, float2 index : TEXCOORD0,
                out float4 clip : SV_Position)
{
    float2 cell = index + float2(-_Grid.w, TransformObjectToWorld(float3(0, 0, 0)).y);
    float age;
    float3 center;
    Shatter(cell, position, normal, age, center);
    clip = ShadowClip(center + position, normal);
}

float4 FragShadow(float4 position : SV_Position) : SV_Target
{
    return 0;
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
            #pragma vertex VertWall
            #pragma fragment FragWall
            ENDHLSL
        }

        Pass
        {
            Name "Shadow"
            Tags { "LightMode" = "ShadowCaster" }
            ColorMask 0
            HLSLPROGRAM
            #pragma vertex VertShadow
            #pragma fragment FragShadow
            ENDHLSL
        }
    }
}
