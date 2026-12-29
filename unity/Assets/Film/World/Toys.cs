using UnityEngine;
using static Bloom.Motion;
using static Bloom.Place;

namespace Bloom {

// Things that turn up in more than one scene of the round world
static class Toys
{
    public static void Spark(World w, Vector3 p, float t, float size = 1, char ink = 'w')
    {
        if (t is < 0 or >= 1) return;
        var turn = Quaternion.LookRotation(w.Lens.GetColumn(2), w.Lens.GetColumn(1));
        var mesh = w.Model("spark." + ink, () => new Voxels(7, 7, 1, V(3.5f, 3.5f, .5f)).Box(3, 0, 0, 1, 7, 1, ink).Box(0, 3, 0, 7, 1, 1, ink).Box(2, 2, 0, 3, 3, 1, ink));
        w.Put(mesh, To(p).Turn(turn).Roll(90 * t).Size(World.Dot * 2 * size * Hop(Mathf.Clamp(t, .001f, .999f))));
    }

    public static Mesh Cube(World w, char ink) => w.Model("cube." + ink, () => new Voxels(1, 1, 1, Vector3.one * .5f).Box(0, 0, 0, 1, 1, 1, ink));

    // Paper snow. It falls in a box around the eye that wraps around.
    public static void Confetti(World w, float b, int count, string inks, float box = 26, float size = .22f, float speed = 1.6f)
    {
        var eye = w.Lens.GetPosition() + (Vector3)w.Lens.GetColumn(2) * box * .5f;
        for (var i = 0; i < count; i++)
        {
            float Wrap(float x, float center) => center + (Mathf.Repeat(x - center + box * .5f, box) - box * .5f);
            var p = V(Wrap(Chance(i) * box + 1.2f * Wave(b * .2f + Chance(i, 3)), eye.x), Wrap(Chance(i, 1) * box - b * speed * (.6f + Chance(i, 4)), eye.y), Wrap(Chance(i, 2) * box, eye.z));
            if ((p - w.Lens.GetPosition()).magnitude < 2.5f) continue;
            w.Put(Cube(w, inks[i % inks.Length]), To(p).Turn(Quaternion.Euler(b * 70 + i * 37, b * 95 + i * 71, i * 53)).Size(size, size, size * .25f));
        }
    }

    // A ribbon of cubes along a path
    public static void Ribbon(World w, System.Func<float, Vector3> path, float t, float length, char ink, float size = .5f, int count = 36)
    {
        for (var i = 0; i < count; i++)
        {
            var (a, b) = (path(t - length * i / count), path(t - length * (i + 1) / count));
            if ((a - b).sqrMagnitude < 1e-6f) continue;
            var thin = size * (1 - .8f * i / count);
            w.Put(Cube(w, ink), To((a + b) / 2).Turn(Quaternion.LookRotation(b - a)).Size(thin, thin, Vector3.Distance(a, b) * 1.05f));
        }
    }

    public static Mesh Petal(World w, char ink) => w.Model("petal.small." + ink, () => Sculptor.Petal(9, 7, ink, 'w'));

    // Zero is a bud, one is wide open. The flower faces up. As a stage it
    // lies flat and does without the inner ring.
    public static void Flower(World w, Matrix4x4 m, float open, float size, float b, bool face = true, bool stage = false)
    {
        const int Petals = 9;
        for (var ring = 0; ring < (stage ? 2 : 3); ring++)
            for (var i = 0; i < Petals; i++)
            {
                var late = Mathf.Clamp01(open * 1.5f - .5f * i / Petals);
                var wide = (stage ? 87 - 6 * ring : 82 - 17 * ring) + 3 * Wave(b * .5f + i * .22f + ring * .3f);
                var length = new[] { 1, .78f, .5f }[ring] * size / 48;
                var (ink, vein) = ("pPy"[ring], "rpY"[ring]);
                var petal = w.Model("petal." + ink, () => Sculptor.Petal(48, 33, ink, vein));
                w.Put(petal, m.Yaw((i + ring * .5f) * 360 / Petals).Move(0, .01f * ring * size, -(.19f - .035f * ring) * size).Pitch(-Mathf.Lerp(3, wide, Pop(0, 1, late)))
                              .Size(length * Mathf.Lerp(.55f, 1, open), length, size / 48));
            }
        if (stage) return;
        var heart = w.Model(face ? "heart.face" : "heart", () => Sculptor.Ball(13, 'y', face ? w.Art["petal.face"] : null, 'Y'));
        var r = size / 13 * Mathf.Lerp(.3f, 1, open);
        w.Put(heart, m.Move(0, .07f * size, 0).Pitch(90).Size(.24f * r, .24f * r, .13f * r));
    }

    public static void Title(World w, float t, System.Func<int, Matrix4x4> where)
    {
        for (var i = 0; i < 8; i++)
        {
            var age = t - Score.Mora(i);
            if (age >= 0) w.Put(Signs.Title(w, i), where(i).Size(Pop(0, .35f, age)));
        }
    }
}

} // namespace Bloom
