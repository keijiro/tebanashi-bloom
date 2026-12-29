using UnityEngine;
using static Bloom.Motion;
using static Bloom.Props;

namespace Bloom {

// Steps that come back in every chorus.
static class Dance
{
    // One bar of the hook: sway, sway, open, and two claps over the hat.
    public static void Pose(Witch w, float b, float lag = 0)
    {
        var bar = Mathf.Repeat(b, 4);
        var t = bar - lag;
        var clap = bar is >= 2.7f and < 3.9f;
        if (clap)
        {
            var gap = 1.5f + 13 * Mathf.Abs(Mathf.Sin((bar - 3) * 2 * Mathf.PI));
            (w.Left, w.Right) = (At(-gap, -31), At(gap, -31));
            w.Eyes = "happy";
        }
        else
        {
            var sway = Wave(t * .5f);
            (w.Left, w.Right) = (At(-15 + 3 * sway, -13 - 5 * sway), At(15 + 3 * sway, -13 + 5 * sway));
        }
        w.Head = At(0, bar > 3 ? 0 : Mathf.Round(Beat(b)));
        w.Hat = 4 * Hit(bar, .15f, 3, 3.5f);
        w.LeftFoot = At(-4 + 3 * Wave(t * .5f), 20);
        w.RightFoot = At(4 + 3 * Wave(t * .5f), 20);
        w.Sag = 2 * Beat(b);
        w.Wag = 2 * Wave(b);
    }

    // The rhythm of the scat, which the chopped voice of the drops keeps.
    public static float[] Scat => new[] { 0, .5f, .78f, 1.28f, 2, 2.28f, 2.5f, 3 };

    // Notes of that rhythm so far, and beats since the last one.
    public static (int, float) Chop(float b)
    {
        var bar = Mathf.FloorToInt(b / 4);
        var n = Count(b - bar * 4, Scat);
        return (bar * 8 + n - 1, b - bar * 4 - Scat[Mathf.Max(n - 1, 0)]);
    }

    // A pose on every note, held until the next.
    public static void Vogue(Witch w, float b, int offset = 0)
    {
        var (n, t) = Chop(b);
        var poses = new[]
        {
            (At(-15, -14), At(12, 10)), (At(-12, 10), At(15, -14)), (At(-19, 2), At(19, 2)), (At(-4, -31), At(4, -31)),
            (At(-10, 11), At(19, -4)), (At(-19, -4), At(10, 11)), (At(-16, -16), At(16, -16)), (At(-8, 8), At(8, 8))
        };
        var (l0, r0) = poses[(n + offset + 7) % 8];
        var (l1, r1) = poses[(n + offset) % 8];
        var k = Out(0, .16f, t);
        (w.Left, w.Right) = (Vector2.Lerp(l0, l1, k), Vector2.Lerp(r0, r1, k));
        w.Head = At(n % 2 == 0 ? -1 : 1, Mathf.Exp(-t * 7) * 2);
        w.Hat = 3 * Mathf.Exp(-t * 8);
        if (w.Riding) return;
        var step = n % 2 == 0;
        w.LeftFoot = At(step ? -9 : -4, step ? 17 : 20);
        w.RightFoot = At(step ? 4 : 9, step ? 20 : 17);
    }

    public static void Claps(Canvas g, float b, float x, float y)
    {
        var bar = Mathf.Repeat(b, 4);
        Burst(g, x, y, (bar - 3) * 2.2f, 13, 'w', 8, 1);
        Burst(g, x, y, (bar - 3.5f) * 2.2f, 13, 'w', 8, 1);
    }

    public static void Line(Stage s, float b, float y, float gap = 58, string who = "badc", bool riding = true)
    {
        for (var i = 0; i < who.Length; i++)
        {
            var x = 120 + (i - (who.Length - 1) / 2f) * gap;
            var w = new Witch { Who = who[i], Voice = 'a', Riding = riding, Mouth = "grin" };
            Pose(w, b, i * .08f);
            var dy = y + i % 2 * 5 - 4 * Hop(b);
            w.Draw(s, x, dy);
            Claps(s.Canvas, b, x, dy - 32);
        }
    }
}

} // namespace Bloom
