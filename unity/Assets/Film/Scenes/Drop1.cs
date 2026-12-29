using UnityEngine;
using static Bloom.Motion;
using static Bloom.Props;

namespace Bloom {

static class Drop1
{
    // Inside the flower
    public static void Rosette(Stage s, float b)
    {
        var g = s.Canvas;
        var (n, t) = Dance.Chop(b);
        var kick = Mathf.Exp(-t * 5);
        var layer = g.Layer();
        layer.Stripes(-b * 24, 15, 'p', 'r', 0);
        for (var i = 0; i < 5; i++)
        {
            Petal(layer, 120 + i * 34 - b * 3 % 34, 78, 40, 22, .5f + .3f * Wave(b * .25f), "PywsG"[(i + n / 8) % 5]);
            Flower(layer, 136 + i * 34 - b * 3 % 34, 74, 9 + 3 * kick, b * .4f, "wyPwV"[i], 'o');
        }
        g.Fold(layer, 6, b * .05f + n * .13f - kick * .1f, 1 - .12f * kick);
        g.Disc(120, 68, 45 + 5 * kick, 'k');
        g.Disc(120, 68, 44 + 5 * kick, 'y');
        g.Disc(120, 68, 39 + 5 * kick, 'Y');

        for (var i = 0; i < 4; i++)
        {
            var w = new Witch { Who = "badc"[i], Eyes = n % 8 < 4 ? "happy" : "open", Mouth = "a" };
            Dance.Vogue(w, b);
            w.Draw(s, 33 + i * 58, 92 + i % 2 * 6 - 5 * kick);
        }
        g.Shake(0, b < 1 ? 4 * Mathf.Exp(-b * 5) * Wave(b * 8) : 0);
    }

    // Four prints of the same joke, one of them redone on every note
    public static void Prints(Stage s, float b)
    {
        var g = s.Canvas;
        var (n, t) = Dance.Chop(b);
        for (var i = 0; i < 4; i++)
        {
            var last = n - (n - i + 4) % 4;
            var (px, py) = (i % 2 * 120, i / 2 * 68);
            var tile = g.Layer(1);
            var seed = last + 8;
            if (seed % 3 == 0) tile.Rays(60, 40, b * .1f, 8, 'k', 'w');
            else if (seed % 3 == 1) tile.Fill('w');
            else tile.Fill('y');
            if (seed % 3 == 1) tile.Polka(0, 0, 12, 2, 'E');

            var head = g.Layer();
            s.Canvas = head;
            new Witch
            {
                Who = "abdc"[seed % 4], Eyes = new[] { "wink", "happy", "star", "open", "wide" }[seed % 5],
                Mouth = new[] { "grin", "a", "cat", "o" }[seed % 4], Look = At(seed % 3 - 1, 0)
            }.DrawHead(s, 60, 40);
            s.Canvas = g;
            var bump = i == n % 4 ? Mathf.Exp(-t * 6) : 0;
            tile.Paste(head.Twice(), 120, 80, 60, 63 + bump * 6, 1 + bump * .15f, 1 - bump * .15f, .1f * Wave(seed * .3f));
            tile.Dye(g.Dress("print." + "abcd"[(seed / 4 + i) % 4]));
            g.Panel(tile, 0, 0, px, py, 120, 68);
        }
        g.Rect(119, 0, 2, 135, 'k');
        g.Rect(0, 67, 240, 2, 'k');
    }

    // Brooms on the upper stage, socks on the lower
    public static void KickLine(Stage s, float b)
    {
        var g = s.Canvas;
        var (n, t) = Dance.Chop(b);
        var side = n % 2 * 2 - 1;
        var swing = side * Out(0, .25f, t);
        g.Fill('v');
        g.Rays(120, 66, b * .04f, 14, 'v', 'V');
        g.Rect(0, 62, 240, 6, 'k');
        g.Rect(0, 63, 240, 4, 'y');
        for (var i = 0; i < 20; i++) g.Rect(4 + i * 12, 64, 3, 2, (i + n) % 2 == 0 ? 'w' : 'o');
        for (var i = 0; i < 8; i++)
        {
            var (x, y) = (16 + i * 30f, 48 - 5 * Mathf.Exp(-t * 5));
            Broom(g, x, y, -Mathf.PI / 2 + swing * .22f, 9 * swing);
        }

        g.Rect(0, 68, 240, 67, 'p');
        g.Rect(0, 124, 240, 11, 'u');
        for (var i = 0; i < 6; i++)
        {
            var x = 20 + i * 40;
            var dye = g.Dress("badcba"[i].ToString());
            var (ink, stripe, dress) = ((char)dye[(byte)'8'], (char)dye[(byte)'9'], (char)dye[(byte)'6']);
            for (var leg = 0; leg < 2; leg++)
            {
                var kicks = (n + leg) % 2 == 0;
                var up = kicks ? Out(0, .2f, t) : 0;
                var hip = At(x - 5 + leg * 10, 80);
                var foot = Vector2.Lerp(At(x - 6 + leg * 12, 119), At(x + side * 24, 92), up);
                g.Hose(hip, (hip + foot) / 2 + At(side * 4 * up, 5 * up), foot, 3, ink, stripe, 5);
                g.Disc(foot.x + 1, foot.y + 2, 5, 'k');
            }
            g.Poly('k', At(x - 13, 67), At(x + 14, 67), At(x + 18, 85), At(x - 17, 85));
            g.Poly(dress, At(x - 12, 67), At(x + 13, 67), At(x + 16, 84), At(x - 15, 84));
        }
    }

    // Meanwhile, at the window
    public static void Notice(Stage s, float b)
    {
        var g = s.Canvas;
        var beat = Mathf.FloorToInt(b);
        g.Stripes(0, 14, 'n', 'K', 0);
        g.Box(18, 12, 204, 104, 'W');
        g.Box(23, 17, 194, 94, 'y');
        g.Rays(120, 128, b * .1f, 10, 'y', 'o');
        for (var i = 0; i < 2; i++)
        {
            g.Rect(i * 217, 0, 23, 135, 'n');
            g.Rect(0, i * 111, 240, i == 0 ? 17 : 24, 'n');
        }
        for (var i = 0; i < 3; i++)
            new Elder { Who = "abc"[i], Eyes = "open", Mouth = "sad", Look = At(beat % 2 == 0 ? -4 : 4, 0), Slump = .3f + .2f * Beat(b) * i }
                .Draw(g, 58 + i * 62, 112);
        g.Rect(18, 111, 204, 6, 'k');
        g.Rect(19, 112, 202, 4, 'W');
        if (b > .5f) Speech(g, b < 1.6f ? "……" : "……？", 206, 24, b - .5f, tail: -1);
    }

    // あっはっは
    public static void Laugh(Stage s, float b)
    {
        var g = s.Canvas;
        g.Rays(120, 68, b * .2f, 10, 'r', 'o');
        var n = Mathf.Clamp((int)(b * 4) + 1, 1, 5);
        for (var i = 0; i < 4; i++)
        {
            var layer = g.Layer();
            s.Canvas = layer;
            new Witch { Who = "badc"[i], Voice = 'a', Eyes = i == 2 ? "tight" : "happy", Mouth = "a", Hat = 2 * Hop(b * 4) }.DrawHead(s, 60, 40);
            s.Canvas = g;
            var tilt = .16f * Wave(b + i * .25f);
            g.Paste(layer.Rim('w').Twice(), 120, 66, 30 + i * 60, 62 + i % 2 * 42 - 5 * Hop(b * 4 + i * .5f), 1, 1, tilt);
        }
        for (var i = 0; i < n; i++)
            g.Print(i % 2 == 0 ? "は" : "っ", 24 + i * 46, 4 + i % 2 * 9 - 3 * Hop(b * 2 + i * .3f), 'y', "kw", true, 2);
    }

    // Flowers make good trampolines.
    public static void Bounce(Stage s, float b)
    {
        var g = s.Canvas;
        g.Ramp(0, 135, "bsSPY");
        Cloud(g, 30, 60, 13);
        Cloud(g, 200, 44, 16);
        Hills(g, 30, 134, 26, 'g');
        for (var i = 0; i < 4; i++)
        {
            // Down on the backbeat; at the end they do not come down.
            var t = b / 2 + i % 2 * .5f;
            var leave = Mathf.Max(0, b - 6.5f - i * .1f);
            var hop = Hop(t);
            var press = Mathf.Exp(-Mathf.Repeat(t, 1) * 7);
            var x = 33 + i * 58;
            var stem = 116 + 7 * press;
            g.Hose(At(x, 140), At(x + 4 * Wave(b * .5f), 130), At(x, stem), 1, 'G');
            for (var j = 0; j < 7; j++)
            {
                var a = (j - 3) * .52f;
                Petal(g, x, stem, 26 - 4 * press, 13, a * (1 + .25f * press), "pwyV"[i]);
            }
            g.Oval(x, stem, 9, 4, 'k');
            g.Oval(x, stem, 8, 3, 'o');
            var spin = i % 2 == 0 && b > 2 ? Mathf.Repeat(t, 1) * 2 * Mathf.PI : 0;
            var layer = g.Layer();
            s.Canvas = layer;
            new Witch
            {
                Who = "badc"[i], Eyes = hop > .5f ? "star" : "happy", Mouth = "a", Hat = 5 * hop,
                Left = At(-15, 4 - 18 * hop), Right = At(15, 4 - 18 * hop),
                LeftFoot = At(-3 - 7 * hop, 20 - 4 * hop), RightFoot = At(3 + 7 * hop, 20 - 4 * hop)
            }.Draw(s, 120, 68);
            s.Canvas = g;
            var y = stem - 26 - 58 * hop + 6 * press - 190 * leave;
            g.Paste(layer, 120, 74, x, y, 1 + .14f * press, 1 - .2f * press, spin);
        }
    }
}

} // namespace Bloom
