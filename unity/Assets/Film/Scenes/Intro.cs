using UnityEngine;
using static Bloom.Motion;
using static Bloom.Props;

namespace Bloom {

static class Intro
{
    // The rhythm of the scat and of the strings that take it over.
    static float[] Scat => new[] { 0, .5f, .78f, 1.28f, 2, 2.28f, 2.5f, 3 };

    // While the song sounds like a radio, the screen has four greens.
    public static void Radio(Stage s, float b)
    {
        var g = s.Canvas;
        Room(s, b, 0);

        var rattle = new[] { 0, .5f, .78f, 1.28f, 2, 2.28f, 2.5f, 3 };
        for (var bar = 0; bar < 4; bar++)
            for (var i = 0; i < 8; i++)
            {
                var last = bar == 3 && i > 3;
                var onset = last ? 14.5f + new[] { 0, .28f, .5f, .78f }[i - 4] : bar * 4 + rattle[i];
                Sing(g, last ? i % 2 == 0 ? "ぱ" : "ら" : i % 4 == 3 ? "や" : "ぱ", b - onset, bar * 8 + i);
            }
        Sing(g, "ぱ", b - 15.5f, 40);
        Sing(g, "ら", b - 15.78f, 41);

        g.Dye(g.Dress("lcd"));
        g.Veil('L', 1 - Ramp(-1.2f, -.2f, b));
    }

    static void Sing(Canvas g, string syllable, float t, int seed)
    {
        if (t <= 0 || t > 2.4f) return;
        var side = seed % 2 * 2 - 1;
        var x = 96 + side * (8 + 34 * Chance(seed)) * Out(0, 1.8f, t);
        var y = 52 - (18 + 22 * Chance(seed, 1)) * Out(0, 1.2f, t) + 2 * Wave(t);
        if (t < 2 || t * 16 % 2 < 1) g.Print(syllable, x, y - 6, 'k', "w", true);
    }

    // Everything is where it will be needed when the door gives way.
    static void Room(Stage s, float b, float open)
    {
        var g = s.Canvas;
        g.Fill('P');
        g.Polka(6, 4, 14, 2, 'p');
        g.Rect(0, 104, 240, 31, 'C');
        g.Rect(0, 104, 240, 2, 'k');
        for (var i = 0; i < 9; i++) g.Line(At(i * 34 - 20, 106), At(i * 44 - 60, 135), 'c');

        // Window
        g.Box(14, 16, 48, 48, 's');
        g.Panel(Morning(g, b), 16, 18, 16, 18, 44, 44);
        g.Rect(37, 16, 2, 48, 'k');
        g.Rect(14, 39, 48, 2, 'k');
        g.Box(10, 63, 56, 5, 'W');

        Closet(g, b, open);

        // Table, radio and cat
        var pump = Beat(b) * 2;
        g.Rect(72, 92, 4, 34, 'k');
        g.Rect(150, 92, 4, 34, 'k');
        g.Box(62, 86, 102, 8, 'r');
        for (var i = 0; i < 10; i++) g.Rect(64 + i * 10, 88, 5, 4, 'w');
        g.Line(At(126, 54 + pump), At(140 + Wave(b * .5f) * 2, 24), 'k', 2);
        g.Ball(140 + Wave(b * .5f) * 2, 23, 2, 'r');
        g.Box(70 - pump, 52 + pump, 62 + pump * 2, 35 - pump, 'o');
        g.Rect(72 - pump, 54 + pump, 58 + pump * 2, 3, 'y');
        g.Ball(88, 71, 12 + pump * .5f, 'W');
        for (var i = 0; i < 25; i++)
            if ((i % 5 - 2) * (i % 5 - 2) + (i / 5 - 2) * (i / 5 - 2) < 7)
                g.Rect(79 + i % 5 * 4, 62 + i / 5 * 4, 2, 2, 'k');
        g.Box(106, 60, 22, 12, 'Y');
        g.Rect(109 + Mathf.PingPong(b, 14), 62, 1, 8, 'r');
        g.Ball(111, 79, 2, 'w');
        g.Ball(122, 79, 2, 'w');

        var nod = Mathf.Repeat(b, 2) < 1;
        var fright = b > 14 && b < 20;
        g.Cel(fright ? "cat.scare" : nod ? "cat.sit" : "cat.blink", 148, 86 - (fright ? 6 * Hop(b * 2) : 0));
    }

    static Canvas Morning(Canvas g, float b)
    {
        var view = g.Layer(3);
        view.Fill('s');
        Cloud(view, 60 - b * 1.2f, 34, 9);
        Cloud(view, 88 - b * 1.2f, 44, 7);
        view.Rect(16, 56, 48, 8, 'g');
        return view;
    }

    static void Closet(Canvas g, float b, float open)
    {
        // The toms knock from the inside.
        var knock = Hit(b, .12f, 6, 6.5f, 10, 10.5f, 14, 14.28f, 14.5f, 14.78f, 15, 15.28f, 15.5f, 15.78f);
        if (b < 6 || b > 16) knock = 0;
        var x = 180 + 3 * knock * (Mathf.Repeat(b * 8, 2) < 1 ? 1 : -1);

        g.Box(174, 20, 56, 86, 'W');
        g.Rect(178, 24, 48, 80, open > 0 ? 'Y' : 'k');
        if (open <= 0)
        {
            g.Box(x, 26, 44, 78, 't');
            g.Box(x + 7, 32, 30, 26, 'm');
            g.Box(x + 7, 72, 30, 26, 'm');
            g.Ball(x + 7, 66, 2, 'y');
            g.Box(x + 4, 42, 36, 16, 'W');
            g.Print("ほうき", x + 22, 44, 'k', "");
            for (var i = 0; i < 4; i++)
                if (knock > .2f) Sparkle(g, x + (i % 2 == 0 ? -4 : 48), 34 + i * 18, 1 - knock, 'k');
        }
        else
        {
            // Flat against the wall already.
            g.Poly('k', At(228, 22), At(241, 14), At(241, 116), At(228, 106));
            g.Poly('t', At(229, 24), At(240, 17), At(240, 113), At(229, 104));
        }
    }

    public static void Burst(Stage s, float b)
    {
        var g = s.Canvas;
        g.Rays(203, 64, b * .1f, 9, 'y', 'Y');
        var room = g.Layer(1);
        var glow = Out(0, .6f, b) * 70 + 14 * Beat(b);
        // Repaint the room, leaving the rays in a ball of light at the door.
        s.Canvas = room;
        Room(s, b + 16, 1);
        s.Canvas = g;
        g.Reveal(room, (x, y) => (x - 203) * (x - 203) + (y - 64) * (y - 64) > glow * glow);

        for (var i = 0; i < 22; i++)
        {
            var t = b - i * .17f;
            if (t < 0 || t > 1.6f) continue;
            var a = Mathf.PI * (.72f + .62f * Chance(i));
            var r = 10 + 240 * t * t * .5f + 60 * t;
            var (x, y) = (203 + Mathf.Cos(a) * r, 66 + Mathf.Sin(a) * r * .8f);
            Broom(g, x, y, a + .15f * Wave(b * 2 + Chance(i, 1)), 4 * Wave(b * 2 + i), i % 4 == 3);
        }
        Props.Burst(g, 203, 64, b, 90, 'w', 16, 3);
        Props.Burst(g, 203, 64, b - 1, 110, 'w', 16, 3);
        g.Shake(5 * Mathf.Exp(-b * 1.6f) * Wave(b * 9), 4 * Mathf.Exp(-b * 1.6f) * Wave(b * 7 + .3f));
    }

    public static void Title(Stage s, float b)
    {
        var g = s.Canvas;
        g.Rays(120, 88, b * .05f, 12, 's', 'S');
        Cloud(g, 30 + b * 2, 60, 15);
        Cloud(g, 214 + b, 40, 12);
        Hills(g, b * 3, 128, 22, 'G');
        Town(g, b * 7, 130);

        for (var i = 0; i < 4; i++)
        {
            // Crossing behind the title, one to a beat.
            var t = Ramp(4 + i, 5.8f + i, b);
            if (t <= 0 || t >= 1) continue;
            var right = i % 2 == 0;
            var x = Mathf.Lerp(-30, 270, right ? t : 1 - t);
            var y = 32 + i * 18 + 6 * Wave(t);
            g.Cel(b * 4 % 2 < 1 ? "mini.a" : "mini.b", x, y, g.Dress("badc"[i].ToString()), !right);
            for (var j = 1; j < 6; j++)
                Sparkle(g, x - (right ? 1 : -1) * (8 + j * 9), y + 3 * Wave(j * .3f + b), Mathf.Repeat(b * 2 + j * .3f, 1), 'y');
        }

        Logo(g, b);

        for (var i = 0; i < 4; i++)
        {
            var t = b - 8 - i * .25f;
            if (t < 0) continue;
            var off = Ramp(10.6f + i * .15f, 11.8f + i * .15f, b);
            var x = 33 + i * 58 + off * off * 260;
            new Witch
            {
                Who = "badc"[i], Riding = true, Mouth = "grin",
                Left = At(-15, -12 + 4 * Wave(b * .5f + i * .25f)),
                Right = At(15, -12 - 4 * Wave(b * .5f + i * .25f)),
                LeftFoot = At(-4 - off * 8, 20), RightFoot = At(4 - off * 8, 20),
                Hat = 3 * Hit(b, .2f, 8.78f, 9.5f), Sag = 2 * Beat(b), Wag = 2 * Wave(b)
            }.Draw(s, x, 110 + 60 * (1 - Pop(0, .7f, t)) - 3 * Hop(b));
        }
    }

    static void Logo(Canvas g, float b)
    {
        const string Hands = "手ばなし", Bloom = "ブルーム";
        Vector2 Land(int i)
        {
            var t = b - Scat[i];
            if (t < 0) return At(float.NaN, 0);
            var sway = b > 4 ? 2 * Wave(b * .5f + i * .12f) : 0;
            return At(0, -70 * (1 - Pop(0, .5f, t)) + sway);
        }

        var lift = 10 * Out(7.6f, 8.2f, b);
        // The shadow, the letters, and a flower where the last stroke ends.
        g.Print(Hands, 123, 21 - lift, 'n', "n", true, 3, Land);
        g.Print(Bloom, 123, 59 - lift, 'n', "n", true, 3, i => Land(i + 4));
        g.Print(Hands, 120, 17 - lift, 'y', "kw", true, 3, Land);
        g.Print(Bloom, 120, 55 - lift, 'p', "kw", true, 3, i => Land(i + 4));
        for (var i = 0; i < 4; i++)
        {
            var t = b - new[] { 8, 8.78f, 9.5f, 10.5f }[i];
            if (t < 0) continue;
            var (x, y) = (i % 2 == 0 ? 52 : 190, i < 2 ? 14 : 70);
            Flower(g, x, y, 11 * Pop(0, .5f, t), b * .3f, "wroV"[i], 'y', 5, true);
        }
        if (b is > 3.5f and < 8) g.Print("TEBANASHI BLOOM", 120, 98, 'w', "kv");
    }
}

} // namespace Bloom
