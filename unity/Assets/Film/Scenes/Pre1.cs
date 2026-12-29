using UnityEngine;
using static Bloom.Motion;
using static Bloom.Props;

namespace Bloom {

static class Pre1
{
    // 一本 二本 指を はなして. Her own view of it: two hands, a stick, and a
    // long way down.
    public static void Fingers(Stage s, float b)
    {
        if (b >= 12)
        {
            LetGo(s, b - 12);
            return;
        }
        var g = s.Canvas;
        Ground(g, b);

        const float Y = 72;
        // One, two, and then the rest of them until a single one is left.
        // From the thumb outward; the last finger never gets its turn.
        var left = new[] { 9, .5f, 4, 8, 8.5f };
        var right = new[] { 11, 9.5f, 10, 10.5f, 99 };
        var free = Out(9.2f, 9.9f, b);
        var cling = b > 11 ? Mathf.Round(Wave(b * 6)) : 0;
        var (l, r) = (At(62 - 3 * free, Y - 15 * free + 2 * free * Wave(b)), At(178 + cling, Y));

        Thumb(g, l, -1, b - left[0], false);
        Thumb(g, r, 1, b - right[0], false);
        g.Rect(0, Y - 6, 240, 13, 'k');
        g.Rect(0, Y - 5, 240, 11, 'C');
        g.Rect(0, Y - 4, 240, 2, 'f');
        g.Rect(0, Y + 2, 240, 4, 'c');
        for (var i = 0; i < 7; i++) g.Rect(i * 41 - 12, Y - 1 + i % 2, 13, 1, 'c');
        Grip(g, l, -1, b, left);
        Grip(g, r, 1, b, right);
    }

    // The town from straight above, without outlines to keep it far away
    static void Ground(Canvas g, float b)
    {
        var shift = b * 14;
        var first = Mathf.FloorToInt(-shift / 48) - 1;
        for (var i = first; i < first + 8; i++)
            for (var j = 0; j < 4; j++)
            {
                var seed = i * 4 + j;
                var (x, y) = (i * 48 + shift, j * 38 - 8);
                g.Rect(x, y, 48, 38, "MGYM"[(int)(Chance(seed, 1) * 4)]);
                g.Rect(x, y, 48, 3, 'W');
                g.Rect(x, y, 3, 38, 'W');
                for (var k = 0; k < 2; k++)
                {
                    // A roof is two slopes and a chimney. A tree is a dot.
                    var (u, v) = (x + 7 + k * 21, y + 8 + 10 * Chance(seed, k + 2));
                    if (Chance(seed, k + 4) < .4f) g.Disc(u + 7, v + 7, 5, 'm');
                    else
                    {
                        var tone = (int)(Chance(seed, k + 6) * 4);
                        g.Rect(u, v, 15, 7, "PVSF"[tone]);
                        g.Rect(u, v + 7, 15, 7, "pvso"[tone]);
                        g.Rect(u + 10, v + 2, 3, 3, 'w');
                    }
                }
            }
        for (var i = 0; i < 5; i++)
        {
            // Clouds in between, for the height
            var x = Mathf.Repeat(i * 71 + b * 34, 320) - 40;
            var y = 12 + i * 53 % 116;
            g.Oval(x, y + 2, 20, 7, 'S');
            g.Oval(x, y, 20, 7, 'w');
            g.Disc(x - 6, y - 4, 7, 'w');
            g.Disc(x + 6, y - 3, 6, 'w');
        }
        for (var i = 0; i < 7; i++)
            g.Rect(Mathf.Repeat(b * (90 + 40 * Chance(i)) + Chance(i, 1) * 300, 300) - 40, 6 + i * 19, 18 + 14 * Chance(i, 2), 1, 'w');
    }

    // The back of a hand on the stick, or over it, with the arm from below.
    // The side points from the thumb to the little finger.
    static void Grip(Canvas g, Vector2 at, int side, float b, float[] onsets)
    {
        Vector2 On(float u, float v) => at + At(side * u, v);
        Thumb(g, at, side, b - onsets[0], true);
        for (var pass = 0; pass < 2; pass++)
        {
            var (grow, ink) = pass == 0 ? (1, 'k') : (0, 'f');
            g.Poly(ink, On(-15 - grow, -2), On(16 + grow, -2), On(15 + grow, 14), On(11 + grow, 32), On(-10 - grow, 32), On(-15 - grow, 14));
            for (var i = 0; i < 4; i++)
            {
                var t = b - onsets[i + 1];
                var up = Pop(0, .4f, t);
                var u = i * 8 - 11.5f;
                // Bent over the stick, or straight with some life in it
                var spread = (i - 1.2f) * 2.4f + 1.5f * Wave(b * .75f + i * .2f) * Ramp(.4f, 1, t);
                var tip = On(u + spread * up, Mathf.Lerp(-8, -new[] { 29, 33, 30, 23 }[i], up));
                g.Hose(On(u, 0), (On(u, 0) + tip) / 2, tip, 3 + grow, ink, rim: '\0');
                if (pass == 0) continue;
                if (up > .6f)
                {
                    g.Rect(tip.x - 1, tip.y - 2, 4, 5, 'P');
                    g.Rect(tip.x - 1, tip.y - 2, 1, 2, 'w');
                }
                else g.Rect(tip.x - 2, tip.y - 2, 5, 2, 'F');
            }
        }
        for (var i = 0; i < 4; i++) g.Rect(On(i * 8 - 11.5f, 0).x - 1, at.y + 1, 3, 1, 'F');

        // The sleeve
        g.Poly('k', On(-14, 23), On(15, 23), On(38, 80), On(-6, 80));
        g.Poly('v', On(-13, 24), On(14, 24), On(36, 80), On(-4, 80));
        g.Poly('K', On(-13, 24), On(14, 24), On(15, 28), On(-12, 28));

        for (var i = 0; i < 4; i++)
        {
            var tip = On(i * 8 - 11.5f + (i - 1.2f) * 2.4f, -new[] { 29, 33, 30, 23 }[i]);
            Props.Burst(g, tip.x, tip.y, (b - onsets[i + 1]) * 1.4f, 17, 'w', 9, 2);
        }
    }

    // It holds on from below, out of sight.
    static void Thumb(Canvas g, Vector2 at, int side, float t, bool above)
    {
        if (t > 0 != above) return;
        var tip = Vector2.LerpUnclamped(At(-side * 16, 3), At(-side * 27, 1), Pop(0, .4f, t));
        g.Hose(at + At(-side * 9, 18), at + At(-side * 19, 13), at + tip, 3, 'f');
    }

    // The same thing from the outside. It looks smaller from here.
    static void LetGo(Stage s, float b)
    {
        var g = s.Canvas;
        g.Fill('P');
        g.Disc(120, 66, 78 + 3 * Beat(b), 'p');
        g.Disc(120, 66, 64 + 3 * Beat(b), 'P');
        for (var i = 0; i < 9; i++)
        {
            // The air going by
            var x = 260 - Mathf.Repeat(b * (90 + 40 * Chance(i)) + Chance(i, 1) * 300, 300);
            g.Rect(x, 8 + i * 14, 18 + 14 * Chance(i, 2), 1, 'w');
        }
        Props.Burst(g, 120, 78, b * .9f, 120, 'w', 18, 3);

        var free = Pop(0, .5f, b);
        var shiver = Mathf.Round(Wave(b * 4)) * Ramp(.5f, 1, b);
        var layer = g.Layer();
        s.Canvas = layer;
        new Witch
        {
            Riding = true, Eyes = "wide", Mouth = "wavy", Brow = "worry", Look = At(Mathf.Round(Wave(b * .5f)), 1), Hat = 4 * Mathf.Exp(-b * 3),
            Left = Vector2.LerpUnclamped(At(-8, 9), At(-18, -5 + shiver), free), Right = Vector2.LerpUnclamped(At(8, 9), At(18, -5 - shiver), free),
            LeftFoot = At(-4 + shiver, 20), RightFoot = At(4 + shiver, 20), Sag = 1, Wag = 2 * Wave(b * 2)
        }.Draw(s, 60, 42);
        s.Canvas = g;
        g.Paste(layer.Twice(), 120, 84, 120, 80 + 2 * Wave(b * .5f), 1, 1, .05f * Wave(b * .5f));
    }

    // こわい？ まさか
    public static void Dare(Stage s, float b)
    {
        var g = s.Canvas;
        var brave = b >= 4;
        if (brave) g.Rays(120, 76, b * .12f, 11, 'y', 'Y');
        else
        {
            g.Fill('n');
            for (var i = 7; i > 0; i--) g.Disc(120, 76, i * 22 - Mathf.Repeat(b * 11, 22), i % 2 == 0 ? 'n' : 'K');
        }

        // The others have to say it too.
        for (var i = 0; i < 2; i++)
        {
            var side = i * 2 - 1;
            var t = b - (brave ? 6 : 2) - i * .12f;
            var show = Pop(0, .4f, t) * (brave ? 1 : 1 - Ease(3.6f, 4, b));
            if (t <= 0) continue;
            var friend = g.Layer(1);
            s.Canvas = friend;
            new Witch { Who = "bc"[i], Eyes = brave ? "wink" : "wide", Brow = brave ? null : "worry", Mouth = brave ? "grin" : "wavy" }
                .DrawHead(s, 60, 60);
            s.Canvas = g;
            g.Paste(friend.Rim('w'), 60, 60, 120 + side * (136 - 48 * show), 126, 1, 1, -side * .16f);
        }

        var layer = g.Layer();
        s.Canvas = layer;
        new Witch
        {
            Eyes = brave ? b < 4.6f ? "shut" : "wink" : "wide", Brow = brave ? null : "worry", Mouth = brave ? "grin" : "wavy",
            Look = brave ? At(1, 0) : At(Mathf.Round(Wave(b * 4)) * .6f, 0), Hat = brave ? 2 * Beat(b) : 0
        }.DrawHead(s, 60, 34);
        s.Canvas = g;
        var lean = brave ? .06f * Wave(b * .5f) : 0;
        g.Paste(layer.Twice().Twice(), 240, 136, 120, 122 - 5 * Beat(b), 1, 1, lean);
        if (brave)
        {
            Sparkle(g, 172, 70, b - 4.6f);
            Sparkle(g, 180, 82, b - 4.9f, 'y');
        }
        else
        {
            // Sweat
            var drip = Mathf.Repeat(b, 2);
            g.Poly('k', At(177, 60 + drip * 14), At(183, 72 + drip * 14), At(171, 72 + drip * 14));
            g.Ball(177, 73 + drip * 14, 5, 'S');
        }
    }

    // 3 2 1
    public static void Count(Stage s, float b) => Countdown(s, b, "pysr", "rbvw");

    public static void Countdown(Stage s, float b, string papers, string inks)
    {
        var g = s.Canvas;
        var i = Mathf.Clamp((int)b, 0, 3);
        var t = b - i;
        g.Fill(papers[i]);
        if (i < 3)
        {
            // An old film leader: the hand sweeps once in a beat.
            var sweep = t * 2 * Mathf.PI;
            for (var y = 0; y < 135; y++)
                for (var x = 0; x < 240; x++)
                {
                    var a = Mathf.Atan2(x - 120, 68 - y);
                    if ((a < 0 ? a + 2 * Mathf.PI : a) < sweep) g.Dot(x, y, papers[i + 1]);
                }
            g.Rect(0, 67, 240, 2, 'k');
            g.Rect(119, 0, 2, 135, 'k');
            g.Disc(120, 68, 63, 'k');
            g.Disc(120, 68, 61, 'W');
            g.Disc(120, 68, 55, 'k');
            g.Disc(120, 68, 54, 'W');
            var layer = g.Layer();
            layer.Print((3 - i).ToString(), 62, 44, inks[i], "k", true, 4);
            var size = 1 + .25f * (1 - Out(0, .4f, t));
            // The bold digits are five dots wide and sit low in their box.
            g.Paste(layer.Twice(), 122, 144, 120, 68, size, size, -.2f * (1 - Out(0, .4f, t)));

            // Somebody new leans in on every count.
            var side = i % 2 * 2 - 1;
            new Witch { Who = "bcd"[i], Voice = 'a', Mouth = "grin", Eyes = "happy" }
                .DrawHead(s, 120 + side * (150 - 62 * Pop(0, .35f, t)), 118 - 4 * Hop(t));
        }
        else g.Iris(120, 68, 60 * (1 - Out(0, .8f, t)), 'k');
    }

    // ぱっ. The band stops, so the picture does too, until the slap bass
    // lets the camera back out in four steps.
    public static void Release(Stage s, float b)
    {
        var g = s.Canvas;
        var step = Motion.Count(b, 3, 3.28f, 3.5f, 3.78f);
        g.Fill("wysGp"[step]);
        if (step > 0) g.Rays(120, 76, step * .2f, 9, "wysGp"[step], "wYSMP"[step]);

        var layer = g.Layer();
        s.Canvas = layer;
        new Witch
        {
            Eyes = step == 0 ? "wide" : "happy", Mouth = "a", Riding = true, Hat = step == 0 ? 5 : 2,
            Left = At(-19, -9), Right = At(19, -9), LeftFoot = At(-10, 17), RightFoot = At(10, 17), Elbow = -2
        }.Draw(s, 120, 74);
        s.Canvas = g;
        var size = new[] { 2, 1.7f, 1.4f, 1.2f, 1 }[step];
        g.Paste(layer.Twice(), 240, 148, 120, 78, size / 2 * 1.0f, size / 2);
        if (step == 0)
        {
            Props.Burst(g, 120, 66, Mathf.Min(b * 2, .62f), 150, 'k', 20, 3);
            g.Print("ぱ", 38, 14, 'r', "kw", true, 4);
            g.Print("っ", 204, 14, 'r', "kw", true, 4);
        }
        if (b < .12f) g.Fill('w');
    }
}

} // namespace Bloom
