using UnityEngine;
using static Bloom.Motion;
using static Bloom.Props;

namespace Bloom {

static class Pre1
{
    // 一本 二本 指を はなして
    public static void Fingers(Stage s, float b)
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

        // Which finger is up next: one, two, and then all the others.
        float Lift(int i) => i switch { 0 => 0, 7 => 4, _ => 7.6f + i * .5f };
        var free = Ease(12, 13, b);
        var last = b < 4 ? -1 : b < 8 ? 1 : Wave(b * .5f);

        var layer = g.Layer();
        s.Canvas = layer;
        new Witch
        {
            Eyes = b < 4 ? "open" : b > 12 ? "wide" : "half", Mouth = "wavy", Brow = b > 12 ? "worry" : null,
            Look = At(last * 2, 2), Left = At(-9, 10), Right = At(9, 10), Hat = free * 2, Bare = false
        }.Draw(s, 60, 42);
        s.Canvas = g;
        g.Paste(layer.Twice(), 120, 84, 120, 78 + 2 * Wave(b * .5f));

        // A grown-up amount of broomstick
        g.Rect(0, 101, 240, 13, 'k');
        g.Rect(0, 102, 240, 11, 'C');
        g.Rect(0, 103, 240, 2, 'f');
        g.Rect(0, 109, 240, 4, 'c');
        for (var i = 0; i < 6; i++) g.Rect(250 - Mathf.Repeat(b * 60 + i * 47, 280), 106, 12, 1, 'c');

        for (var side = -1; side <= 1; side += 2)
        {
            var shake = b > 12 ? Mathf.Round(Wave(b * 6)) : 0;
            var (hx, hy) = (120 + side * 72, 99 - 18 * free + shake);
            g.Hose(At(120 + side * 26, 98), At(120 + side * 44, 112 - 20 * free), At(hx - side * 14, hy - 1), 7, 'v');
            g.Oval(hx, hy, 22, 10, 'k');
            g.Oval(hx, hy, 21, 9, 'f');
            for (var j = 0; j < 4; j++)
            {
                var i = side < 0 ? j : 4 + j;
                var t = b - Lift(i);
                var up = Pop(0, .5f, t);
                var x = hx - 15 + j * 10;
                var wiggle = t > 0 ? 2.5f * Wave(b * 1.5f + i * .2f) * Ramp(.4f, 1, t) : 0;
                // Curled over the stick, or standing up with a face of its own
                var tip = At(x + wiggle, hy + Mathf.Lerp(12, -27, up));
                g.Hose(At(x, hy), At(x, (hy + tip.y) / 2), tip, 4, 'f');
                if (t < .15f) g.Rect(x - 2, tip.y - 1, 5, 4, 'P');
                else
                {
                    g.Dot((int)tip.x - 2, (int)tip.y, 'k');
                    g.Dot((int)tip.x + 2, (int)tip.y, 'k');
                    g.Rect(tip.x - 1, tip.y + 2, 3, 1, 'r');
                }
                Props.Burst(g, tip.x, tip.y, t * 1.4f, 15, 'w', 7, 1);
            }
        }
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
