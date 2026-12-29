using UnityEngine;
using static Bloom.Motion;
using static Bloom.Props;

namespace Bloom {

static class Verse1
{
    // ほうきが 勝手に 飛んでった
    public static void Rack(Stage s, float b)
    {
        var g = s.Canvas;
        g.Stripes(0, 12, 'M', 'm', 0);
        g.Rect(0, 94, 240, 41, 'C');
        g.Rect(0, 92, 240, 2, 'k');
        for (var i = 0; i < 4; i++) g.Rect(0, 97 + i * i * 4, 240, 1, 'c');

        // The front door stands open.
        g.Box(178, 8, 70, 86, 'W');
        g.Rect(184, 14, 60, 79, 's');
        Cloud(g, 222 - b, 48, 11);
        g.Rect(185, 84, 60, 9, 'G');

        g.Box(12, 32, 150, 7, 'c');
        g.Box(58, 10, 54, 18, 'W');
        g.Print("ほうき", 85, 13, 'k', "");

        for (var i = 0; i < 5; i++)
        {
            var x = 28 + i * 29;
            g.Hose(At(x, 38), At(x + 5, 46), At(x - 1, 47), 0, 'k', rim: '\0');
            var hop = b - 2 - i * .28f;
            var fly = b - 4 - i * .5f;
            if (hop < 0)
            {
                // Waking up from left to right.
                var stir = b > i * .28f ? Wave(b * 2) * .14f : 0;
                Broom(g, x, 84, -Mathf.PI / 2 + stir, stir * 30);
            }
            else if (fly < 0)
            {
                var t = Ramp(0, .7f, hop);
                var y = Mathf.Lerp(84, 58 + (i % 3) * 11, t) - 34 * Hop(Mathf.Min(t, .999f));
                Broom(g, x + 8 * t, y + 2 * Wave(b + i * .3f), -Mathf.PI / 2 * (1 - t), 3 * Wave(b * 2 + i));
                Dust(g, x, 100, hop, 16);
            }
            else
            {
                // A step back, then gone.
                var t = -10 * Hop(Mathf.Min(fly * 2, .999f)) + 420 * Mathf.Max(0, fly - .4f) * Mathf.Max(0, fly - .4f);
                Broom(g, x + 8 + t, 58 + (i % 3) * 11 - t * .08f, -.06f, -4 * Ramp(.3f, .6f, fly));
                Dust(g, x - 6, 72 + (i % 3) * 11, fly - .4f, 22);
            }
        }
        var gawk = b > 4 && b < 7;
        g.Cel(gawk ? "cat.scare" : "cat.sit", 158, 122 - (gawk ? 8 * Hop(b * 2) : 0));
    }

    // 魔女たち ソファで しょんぼり
    public static void Sofa(Stage s, float b)
    {
        var g = s.Canvas;
        var gloom = b >= 4;
        g.Stripes(0, 10, 'V', 'e', 0);
        g.Rect(0, 112, 240, 23, 'u');
        g.Rect(0, 110, 240, 2, 'k');
        for (var i = 0; i < 3; i++)
        {
            // Portraits of better days
            g.Box(36 + i * 68, 8, 26, 24, 'C');
            g.Rect(39 + i * 68, 11, 20, 18, 's');
            g.Cel("speck", 49 + i * 68, 21, g.Dress("elder." + "abc"[i]));
        }
        if (gloom)
        {
            g.Dye(g.Dress("dusk"));
            // The kind of shadow that hangs over people in comics.
            for (var x = 2; x < 240; x += 5) g.Rect(x, 0, 1, 20 + 26 * Chance(x), 'n');
        }

        var giggle = b - 6;
        for (var i = 0; i < 4; i++)
        {
            var up = Out(0, .3f, giggle + .5f - i * .06f);
            if (up <= 0) continue;
            var ha = Hop(Mathf.Max(0, giggle) * 4 + i * .5f) * (giggle < 1.6f ? 3 : 0);
            new Witch { Who = "badc"[i], Voice = 'a', Eyes = "happy", Mouth = "grin", Left = At(-9, 12), Right = At(9, 12) }
                .Draw(s, 25 + i * 63.5f, 96 - 48 * up - ha);
        }

        Couch(g, 14, 64, 212);
        for (var i = 0; i < 3; i++)
        {
            var sink = Pop(2, 2.5f, b - i * .1f) * .45f + Pop(4, 4.6f, b - i * .2f) * .55f;
            new Elder
            {
                Who = "abc"[i], Slump = sink,
                Eyes = b < 2 ? "open" : giggle > 0 ? "look" : b % 4 > 3.7f ? "shut" : "sad",
                Look = giggle > 0 ? At(1, -2) : At(0, sink * 1.5f),
                Hat = -2 * sink
            }.Draw(g, 58 + i * 62, 106);
        }
    }

    // お茶が 冷めてく
    public static void Tea(Stage s, float b)
    {
        var g = s.Canvas;
        var cold = Count(b, 2, 2.5f, 2.78f, 3);
        g.Fill("Ypbbb"[cold]);
        g.Polka(b * 4, b * 4, 24, 5, "yPsss"[cold]);
        g.Checks(0, 100, 12, cold > 1 ? 'S' : 'w', cold > 1 ? 's' : 'r', 100);
        g.Rect(0, 98, 240, 2, 'k');

        var frozen = cold > 3;
        var shiver = b > 2 && b < 5 ? Mathf.Round(Wave(b * 8)) : 0;
        var x = 120 + shiver;
        g.Oval(x, 108, 67, 10, 'k');
        g.Oval(x, 107, 66, 9, 'w');
        g.Oval(x, 106, 52, 5, 'e');
        g.Hose(At(x + 40, 62), At(x + 76, 56), At(x + 34, 92), 3, 'w');
        for (var pass = 1; pass >= 0; pass--)
            for (var y = 54; y <= 106 + pass; y++)
            {
                var v = Mathf.Clamp01((y - 54) / 53f);
                var half = 47 * Mathf.Pow(1 - v * v * .82f, .7f) + pass;
                g.Rect(x - half, y, half * 2, 1, pass == 1 ? 'k' : y > 96 ? 'e' : 'w');
            }
        for (var i = 0; i < 5; i++) g.Disc(x - 34 + i * 17, 80 + i % 2 * 9, 4, cold > 1 ? 's' : 'r');
        g.Oval(x, 54, 48, 10, 'k');
        g.Oval(x, 54, 46, 8, 'e');
        g.Oval(x, 55, 42, 6, "ooCsS"[cold]);

        if (cold == 0)
            for (var i = 0; i < 3; i++)
            {
                var sway = Wave(b * .5f + i * .3f) * 6;
                var rise = 8 * Mathf.Repeat(b + i * .3f, 1);
                g.Hose(At(100 + i * 20, 46 - rise), At(100 + i * 20 + sway * 2, 32 - rise), At(100 + i * 20 - sway, 14 - rise), 2, 'w', rim: '\0');
            }
        for (var i = 0; i < 40 && cold > 0; i++)
            g.Rect(Mathf.Repeat(Chance(i) * 250 + b * 6 + 4 * Wave(b * .3f + Chance(i, 2)), 250) - 5,
                   Mathf.Repeat(Chance(i, 1) * 140 + b * 20, 140), 1 + i % 2, 1 + i % 2, 'w');
        if (!frozen) return;

        for (var i = 0; i < 8; i++)
        {
            var len = (4 + 8 * Chance(i)) * Out(3 + i * .06f, 3.6f + i * .06f, b);
            var ix = x - 42 + i * 12;
            g.Poly('S', At(ix - 3, 59), At(ix + 4, 59), At(ix, 60 + len));
        }

        // Somebody likes it.
        var slide = Ramp(3.6f, 8, b);
        var px = x - 34 + 68 * Mathf.PingPong(slide * 2.4f, 1);
        var spin = b > 5 && b < 6.5f && b * 4 % 2 < 1;
        g.Cel("penguin", px, 57 - 16 * (1 - Out(3.4f, 3.8f, b)) - 10 * Hop(Ramp(5.4f, 6.4f, b) * .999f), null, spin);
        g.Rect(px - 5, 58, 10, 1, 's');
    }

    // ため息 もくもく
    public static void Sigh(Stage s, float b)
    {
        var g = s.Canvas;
        g.Fill('V');
        g.Stripes(b * 4, 14, 'V', 'e');
        var layer = g.Layer();
        var breath = Ease(.2f, 1.6f, b);
        new Elder
        {
            Who = 'a', Eyes = b > .5f ? "shut" : "sad", Mouth = b > .5f ? "sigh" : "sad",
            Look = At(4, 0), Slump = breath, Left = At(-12, 24), Right = At(12, 24)
        }.Draw(layer, 60, 92);
        g.Paste(layer.Twice(), 120, 184, 66, 146);

        for (var i = 0; i < 16; i++)
        {
            var t = b - .7f - i * .36f;
            if (t < 0) continue;
            var grow = Out(0, 3, t);
            var x = 92 + grow * (40 + 110 * Chance(i));
            var y = 96 - grow * (120 * Chance(i, 1) - 36);
            Cloud(g, x, y, (5 + 26 * grow) * (.8f + .5f * Chance(i, 2)) * (.94f + .06f * Beat(b)), 'w', 'e', 'k');
        }

        // At the end nothing else is left to see.
        var fill = Ramp(5.8f, 7.6f, b);
        for (var i = 0; i < 9 && fill > 0; i++)
            Cloud(g, i % 3 * 90 + 20, i / 3 * 48 + 52, 78 * fill * (.7f + .5f * Chance(i, 5)), 'w', fill < .9f ? 'e' : 'w');
    }

    // あらら 窓から 見てるだけ
    public static void Windows(Stage s, float b)
    {
        var g = s.Canvas;
        g.Fill('t');
        for (var y = 0; y < 14; y++)
            for (var x = 0; x < 9; x++)
                if (Chance(x + y * 9) > .55f) g.Rect(x * 30 + y % 2 * 15 - 8, y * 10, 13, 5, 'm');
        g.Rect(0, 122, 240, 13, 'g');

        var inside = g.Layer(2);
        for (var i = 0; i < 3; i++)
        {
            var x = 42 + i * 78;
            var here = b - i;
            var follow = b < 4 ? 3 * Wave(b * .25f - .25f) : Mathf.Lerp(-4, 4, Mathf.Repeat(b - 4, 2) / 2);
            inside.Fill('Y');
            inside.Rect(0, 0, 240, 135, here > 0 ? 'Y' : 'r');
            new Elder
            {
                Who = "abc"[i], Eyes = here < .4f ? "sad" : b % 4 > 3.8f ? "shut" : "wide", Mouth = b < 2 ? "ah" : "sad",
                Look = At(follow, 0)
            }.Draw(inside, 120, 104 - 8 * Pop(0, .4f, here));

            // Fog on the pane where the nose touches it.
            inside.Veil('w', .5f + .3f * Wave(b * .5f + i * .3f), (u, v) => Mathf.Clamp01(1.4f - Vector2.Distance(At(u, v), At(120 + follow, 66)) / 10));
            var curtain = 26 * (1 - Out(0, .4f, here));
            inside.Rect(94, 20, curtain + 4, 90, 'r');
            inside.Rect(146 - curtain, 20, curtain + 4, 90, 'r');

            g.Box(x - 32, 14, 64, 82, 'W');
            g.Box(x - 28, 18, 56, 74, 'k');
            g.Panel(inside, 93, 24, x - 27, 19, 54, 72);
            g.Rect(x - 27, 40, 54, 2, 'W');
            g.Box(x - 36, 94, 72, 10, 'c');
            for (var j = 0; j < 5; j++)
                Flower(g, x - 28 + j * 14, 92 + j % 2 * 2, 6, Wave(b * .5f + j) * .3f, "pyrwo"[(i + j) % 5], 'y');
        }

        for (var i = 0; i < 4; i++)
        {
            var far = Ramp(i * .5f, 3 + i * .5f, b);
            if (far > 0 && far < 1)
                g.Cel(b * 4 % 2 < 1 ? "mini.a" : "mini.b", far * 290 - 25, 70 - 40 * far + 8 * Wave(b * .5f + i * .2f), g.Dress("badc"[i].ToString()));
        }
        for (var i = 0; i < 2; i++)
        {
            var near = Ramp(4 + i * 2, 6 + i * 2, b);
            if (near <= 0 || near >= 1) continue;
            new Witch
            {
                Who = "ad"[i], Riding = true, Mouth = "cat", Eyes = i == 0 ? "wink" : "happy", Look = At(1, 0),
                Left = At(-13, -6 + 5 * Wave(b * 2)), Right = At(14, -10 - 5 * Wave(b * 2)),
                LeftFoot = At(-9, 18), RightFoot = At(-2, 19), Wag = 2 * Wave(b * 2)
            }.Draw(s, near * 330 - 45, 88 - 5 * Hop(near * 2));
        }
    }

    // しましま 靴下 おろしたて
    public static void Socks(Stage s, float b)
    {
        var g = s.Canvas;
        for (var i = 0; i < 4; i++)
        {
            var x = i * 60;
            var who = "badc"[i];
            var dye = g.Dress(who.ToString());
            var (ink, stripe) = ((char)dye[(byte)'8'], (char)dye[(byte)'9']);
            g.Rect(x, 0, 60, 135, "PsGY"[i]);
            for (var j = 0; j < 20; j++)
                if (i % 2 == 0) g.Disc(x + 6 + j % 4 * 16 + j / 4 % 2 * 8, 6 + j / 4 * 28, 4, "psGy"[i] == 's' ? 'S' : 'w');
                else if (j % 2 == 0) g.Rect(x, j * 7, 60, 7, "pSwo"[i]);

            // The dress on top, two legs below, tapping in turn.
            for (var leg = 0; leg < 2; leg++)
            {
                var tap = b >= 2 && Mathf.Repeat(Mathf.Floor(b * 2) + leg + i, 2) < 1 ? Hop(b * 2) * 7 : 0;
                var (cx, foot) = (x + 18 + leg * 24, 112 - tap);
                var knit = Out(i * .25f, 1.6f + i * .25f, b) * 96;
                g.Rect(cx - 8, 20, 17, foot - 20, 'k');
                g.Rect(cx - 7, 20, 15, foot - 20, 'f');
                g.Rect(cx + 5, 20, 3, foot - 20, 'F');
                for (var y = 0; y < knit; y++)
                {
                    var at = foot - y;
                    var band = (y / 8 & 1) == 0;
                    g.Rect(cx - 7, at, 15, 1, band ? stripe : ink);
                    g.Rect(cx + 6, at, 2, 1, band ? 'k' : 'e');
                }
                if (knit > 90) g.Box(cx - 9, foot - 97, 19, 6, ink);
                g.Box(cx - 9, foot, 24, 9, 'k');
                g.Rect(cx - 6, foot + 2, 9, 2, 'E');
                g.Box(cx - 3, foot - 3, 8, 5, 'y');
            }
            g.Box(x + 2, -6, 56, 26 + 3 * Beat(b), (char)dye[(byte)'6']);
            g.Rect(x + 3, 14 + 3 * Beat(b), 54, 4, (char)dye[(byte)'7']);

            if (i > 0) g.Rect(x - 1, 0, 2, 135, 'w');
        }

        for (var i = 0; i < 4; i++)
        {
            // The price tag comes off with a snip.
            var x = i * 60;
            var snip = b - 4 - i * .5f;
            var (tx, ty) = (x + 32f, 62f);
            if (snip > 0) (tx, ty) = (tx + snip * 6, ty - 26 * snip + 70 * snip * snip);
            else g.Line(At(x + 36, 46), At(tx, ty), 'k');
            var hang = snip > 0 ? snip * 5 : .25f * Wave(b * .5f + i * .2f) + .3f;
            var tag = g.Layer(4);
            tag.Box(112, 60, 17, 13, 'w');
            tag.Print("新", 120, 60, 'r', "");
            g.Paste(tag, 113, 62, tx, ty, 1, 1, hang);
            Sparkle(g, x + 42, 48, snip, 'w');
            Sparkle(g, x + 14, 70, snip - .3f, 'w');
            Sparkle(g, x + 34, 92, snip - .6f, 'w');
        }
    }

    // お先に 失礼
    public static void Bow(Stage s, float b)
    {
        var g = s.Canvas;
        g.Ramp(0, 110, "sSW");
        Cloud(g, 40 - b * 2, 44, 17);
        Cloud(g, 190 - b * 1.5f, 30, 14);
        Hills(g, b * 2, 116, 20, 'G');
        Town(g, 20 + b * 4, 128);

        var claps = b >= 6.3f && b < 7.4f;
        for (var i = 0; i < 4; i++)
        {
            var bow = Ease(.2f + i * .15f, .8f + i * .15f, b) * (1 - Ease(3.2f, 3.7f, b));
            var wave = b is > 4 and < 6.3f;
            var away = Ramp(7 + i * .12f, 8.1f + i * .12f, b);
            var x = 33 + i * 58 - 10 * Hop(Mathf.Min(away * 3, .999f)) + 330 * away * away;
            var gap = 7 * Mathf.Abs(Wave((b - 6.5f) * 1));
            new Witch
            {
                Who = "badc"[i], Voice = 'a', Riding = true, Hat = -2 * bow + 4 * Hit(b, .15f, 6.5f, 7),
                Head = At(0, 9 * bow), Look = At(away > 0 ? 2 : 0, 3 * bow),
                Eyes = bow > .4f ? "shut" : claps ? "happy" : "open",
                Left = claps ? At(-3 - gap, 0) : wave ? At(-15, -10) : At(-9, 9 + 3 * bow),
                Right = claps ? At(3 + gap, 0) : wave ? At(15 + 3 * Wave(b * 2), -13) : At(9, 9 + 3 * bow),
                LeftFoot = At(-4 - 9 * away, 20), RightFoot = At(4 - 9 * away, 20),
                Wag = 2 * Wave(b), Sag = Beat(b)
            }.Draw(s, x, 74 + 3 * Wave(b * .5f + i * .2f));
            Dust(g, 33 + i * 58, 88, b - 7.3f - i * .12f, 26);
            if (claps) Sparkle(g, x, 64, 1 - Hit(b, .25f, 6.5f, 7), 'y');
        }
    }

    // 空は がら空き. The sign belongs to a parking lot: full, then vacant.
    public static void Vacant(Stage s, float b)
    {
        var g = s.Canvas;
        g.Ramp(0, 135, "bsS");
        Cloud(g, 210 - b * 2, 34, 8);
        Cloud(g, 118 - b * 3, 118, 13);
        Cloud(g, 250 - b * 5, 128, 30);
        Cloud(g, 44, 132, 34);

        var free = b >= 4;
        var flip = Mathf.Abs(Mathf.Cos(Ramp(3.6f, 4.2f, b) * Mathf.PI));
        g.Box(42, 60, 5, 60, 'E');
        g.Box(16, 18, 57, 46, 'k');
        g.Box(18, 20, 53, 42, 'n');
        g.Print("P", 29, 24, 's', "", true, 1);
        var face = g.Layer(4);
        face.Print(free ? "空" : "満", 120, 60, free ? 'G' : 'r', "", false, 2);
        if (free || b % 1 < .7f) g.Paste(face, 120, 72, 49, 42, 1, flip);
        Sparkle(g, 72, 18, b - 4);

        for (var i = 0; i < 4; i++)
        {
            // Loops, because there is room for them.
            var t = b * 27 - 26 - i * 30;
            var turn = Ramp(4 + i * .4f, 6 + i * .4f, b) * 2 * Mathf.PI;
            var (x, y) = (t + 20 * Mathf.Sin(turn), 62 + 8 * (i % 2) + 20 * (Mathf.Cos(turn) - 1));
            g.Cel(b * 4 % 2 < 1 ? "mini.a" : "mini.b", x, y, 1, 1, -turn, g.Dress("adbc"[i].ToString()));
        }
    }
}

} // namespace Bloom
