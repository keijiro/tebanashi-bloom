using UnityEngine;
using static Bloom.Motion;
using static Bloom.Props;

namespace Bloom {

static class Verse2
{
    // 呪文は もう いらないの
    public static void Book(Stage s, float b)
    {
        var g = s.Canvas;
        g.Fill('n');
        // Shelves
        for (var row = 0; row < 3; row++)
        {
            for (var i = 0; i < 26; i++)
            {
                var h = 18 + Chance(i, row) * 10;
                g.Rect(i * 10 - 4, 32 + row * 34 - h, 8, h, "KvuKtK"[(int)(Chance(i, row + 9) * 6)]);
            }
            g.Rect(0, 32 + row * 34, 240, 3, 'k');
        }
        g.Rect(0, 104, 240, 31, 'K');
        Neon(g, b);

        // The cat plays the talk box.
        var tick = Mathf.Repeat(b, 1);
        g.Cel(tick < .5f ? "cat.sit" : "cat.up", 196, 96 - (tick < .5f ? 0 : 2));
        g.Rect(187, 86 - (tick < .5f ? 0 : 2), 14, 3, 'k');
        g.Rect(188, 87 - (tick < .5f ? 0 : 2), 5, 3, 's');
        g.Rect(195, 87 - (tick < .5f ? 0 : 2), 5, 3, 's');
        g.Box(172, 96, 50, 12, 'E');
        for (var i = 0; i < 11; i++) g.Rect(175 + i * 4, 98, 3, 7, (int)(b * 4) % 11 == i ? 'p' : 'w');
        g.Rect(178, 108, 3, 18, 'k');
        g.Rect(213, 108, 3, 18, 'k');

        var shut = b >= 2;
        var toss = b - 4;
        new Witch
        {
            Eyes = b < 2 ? "half" : toss > 0 ? "wink" : "shut", Mouth = toss > 0 ? "grin" : "flat", Look = At(shut && toss < 0 ? 0 : 1, b < 2 ? 2 : 0),
            Left = toss > 0 ? At(-15, 4) : At(-12, 6), Right = toss > 0 ? Vector2.Lerp(At(12, 6), At(16, -14), Out(0, .3f, toss)) : At(12, 6),
            Hat = 4 * Hit(b, .15f, 2, 4), LeftFoot = At(-4, 20), RightFoot = At(toss > 0 && b % 1 < .5f ? 8 : 4, 20)
        }.Draw(s, 84, 98 - 2 * Hop(b));

        if (toss < 0)
        {
            // Runes climb out until the covers meet.
            for (var i = 0; i < 9 && !shut; i++)
            {
                var t = Mathf.Repeat(b * .7f + Chance(i), 1);
                g.Print("ΩΨ∴◇§"[i % 5].ToString(), 84 + 30 * Wave(t * .5f + Chance(i, 1)) * Chance(i, 2), 92 - 80 * t, "Gsy"[i % 3], "");
            }
            Volume(g, 84, 104 - 2 * Hop(b), shut ? Mathf.Max(0, 1 - (b - 2) * 5) : 1);
            if (shut) Props.Burst(g, 84, 98, (b - 2) * 1.6f, 40, 'w', 12, 2);
            if (shut) g.Print("ぱたん", 84, 28, 'y', "k", true, 2);
        }
        else
        {
            // Over the cat and under the keyboard
            var air = Mathf.Min(toss, 2);
            var layer = g.Layer();
            Volume(layer, 120, 68, 0);
            g.Paste(layer, 120, 68, 92 + air * 52, 96 - 92 * air + 53 * air * air, 1, 1, air * 1.05f * Mathf.PI);
            Dust(g, 196, 130, toss - 2, 26, 'V');
        }
    }

    static void Neon(Canvas g, float b)
    {
        // The sign misses a contact now and then.
        var on = Chance(Mathf.Floor(b * 8), 3) > .12f;
        g.Box(22, 10, 40, 22, 'k');
        g.Print("まほう", 42, 15, on ? 'p' : 'u', "", true);
        if (on) g.Line(At(26, 28), At(58, 28), 's');
    }

    static void Volume(Canvas g, float x, float y, float open)
    {
        var w = 6 + 16 * open;
        if (open <= 0)
        {
            g.Box(x - 11, y - 13, 22, 27, 'r');
            g.Rect(x - 10, y - 12, 3, 25, 'u');
            g.Rect(x + 9, y - 11, 2, 23, 'W');
            g.Star(x + 2, y, 6, 3, 5, 0, 'y');
            return;
        }
        g.Poly('k', At(x, y - 8), At(x + w + 2, y - 13), At(x + w + 2, y + 9), At(x, y + 14), At(x - w - 1, y + 9), At(x - w - 1, y - 13));
        g.Poly('W', At(x, y - 6), At(x + w, y - 11), At(x + w, y + 7), At(x, y + 12), At(x - w, y + 7), At(x - w, y - 11));
        for (var i = 0; i < 4; i++)
        {
            g.Line(At(x - w + 4, y - 6 + i * 4), At(x - 4, y - 2 + i * 4), 'E');
            g.Line(At(x + 4, y - 2 + i * 4), At(x + w - 3, y - 6 + i * 4), 'E');
        }
        g.Line(At(x, y - 6), At(x, y + 12), 'k');
    }

    // 大魔女 いじいじ
    public static void Sulk(Stage s, float b)
    {
        var g = s.Canvas;
        g.Stripes(0, 12, 'K', 'n', 0);
        g.Rect(0, 92, 240, 43, 'u');
        g.Rect(0, 90, 240, 2, 'k');
        g.Poly('v', At(130, 135), At(240, 135), At(204, 92), At(166, 92));

        // A door left ajar, and an audience
        var laugh = b - 6.5f;
        g.Box(14, 18, 50, 74, 'y');
        g.Rect(16, 20, 46, 71, 'Y');
        for (var i = 0; i < 4 && b > 2; i++)
        {
            var peek = Pop(2 + i * .25f, 2.6f + i * .25f, b);
            var ha = laugh > 0 ? 3 * Hop(b * 4 + i * .4f) : 0;
            new Witch { Who = "badc"[i], Voice = 'a', Eyes = laugh > 0 ? "happy" : "open", Look = At(2, 0), Mouth = laugh > 0 ? "a" : "cat" }
                .DrawHead(s, 42 - 40 * (1 - peek) + i % 2 * 9, 50 + i * 24 - ha);
        }
        g.Rect(0, 0, 13, 135, 'n');
        g.Rect(0, 92, 13, 43, 'u');
        g.Poly('k', At(13, 17), At(26, 10), At(26, 104), At(13, 93));
        g.Poly('c', At(14, 19), At(25, 13), At(25, 101), At(14, 91));

        // いじいじ: round and round with one finger, and the film sticks.
        var stuck = b >= 4 && b < 6.4f;
        var t = stuck ? Mathf.Floor(b * 4) / 4 % .5f + 4 : b;
        var a = t * 2 * Mathf.PI;
        var spot = At(146 + 9 * Mathf.Cos(a), 118 + 4 * Mathf.Sin(a));
        for (var i = 0; i < 60; i++)
        {
            var u = i / 60f * 4 * 2 * Mathf.PI;
            if (i < Mathf.Min(b, 4) * 15) g.Rect(146 + (2 + i * .13f) * Mathf.Cos(u) * 1.6f, 118 + (2 + i * .13f) * Mathf.Sin(u) * .7f, 2, 1, 'P');
        }
        new Elder { Who = 'b', Eyes = b % 4 > 3.7f ? "shut" : "sad", Mouth = "sad", Look = At(-4, 3), Slump = .8f, Left = spot - At(186, 91), Right = At(12, 24) }
            .Draw(g, 186, 109);
        for (var i = 0; i < 4; i++)
        {
            var on = b - 4 - i * .5f;
            if (on > 0) g.Print(i % 2 == 0 ? "い" : "じ", 112 + i * 22, 16 + i % 2 * 9, 'V', "kn", true, 2, _ => At(0, -3 * Hop(b * 2 + i * .3f)));
        }
        if (!stuck) return;
        var slice = Mathf.Floor(b * 8);
        g.Sway(y => Chance(y / 9, (int)slice) > .72f ? (Chance(y / 9, (int)slice + 40) - .5f) * 26 : 0);
    }

    // ため息 雲になる. One sigh each, and up it goes.
    public static void Sighs(Stage s, float b)
    {
        var g = s.Canvas;
        g.Ramp(0, 118, "vpoy");
        Hills(g, 60, 122, 34, 'u', 130);
        g.Rect(0, 112, 240, 23, 'K');
        g.Rect(0, 112, 240, 1, 'k');
        Couch(g, 14, 72, 212);

        for (var i = 0; i < 3; i++)
        {
            // In, out, and a look at what has come of it
            var t = b - .5f - i * .5f;
            var again = b - 4.5f - i * .5f;
            var breath = Ease(-.5f, 0, t) * (1 - Ease(0, 1, t)) + Ease(-.5f, 0, again) * (1 - Ease(0, 1, again));
            var blow = t is > 0 and < 1.2f || again is > 0 and < 1.2f;
            var amazed = b > 7;
            new Elder
            {
                Who = "abc"[i], Slump = .9f - .5f * breath, Eyes = amazed ? "wide" : blow || t < 0 ? "shut" : "sad", Mouth = amazed ? "ah" : blow ? "sigh" : "sad",
                Look = At(blow ? 3 : 0, amazed ? -2 : 0), Hat = amazed ? 3 * Mathf.Exp(-(b - 7) * 3) : 0
            }.Draw(g, 58 + i * 62, 114);
        }

        for (var i = 0; i < 3; i++)
        {
            var x = 58 + i * 62;
            var t = b - .5f - i * .5f;
            if (t < 0) continue;
            var again = b - 4.5f - i * .5f;
            var bob = 2 * Wave(b * .5f + i * .3f);
            var home = At(x + 12, 28 + bob);
            Breath(g, At(x + 10, 92), home, t);
            Breath(g, At(x + 10, 92), home, again);

            // 雲になる: the lot of it turns into a cloud on the word.
            var born = t - 1.5f;
            if (born <= 0) continue;
            var size = 14 * Pop(0, .5f, born) + 4 * Pop(1.1f, 1.6f, again);
            Props.Burst(g, home.x, home.y, born * 1.4f, 30, 'w', 12, 2);
            Cloud(g, home.x, home.y + size * .8f, size, 'w', 'e', 'k');
            if (born > .25f) g.Cel("petal.face", home.x + 1, home.y + 1);
        }
        for (var i = 0; i < 3; i++)
        {
            var t = b - .5f - i * .5f;
            if (t is > 0 and < 1.4f) g.Print("はぁ", 58 + i * 62 - 8, 38 - 5 * Out(0, .8f, t), 'w', "kv", true);
        }
    }

    // Puffs from the lips up past the brim of the hat, swelling on the way
    static void Breath(Canvas g, Vector2 lips, Vector2 end, float t)
    {
        for (var i = 0; i < 4; i++)
        {
            var u = Ramp(i * .24f, .9f + i * .24f, t);
            if (u <= 0 || u >= 1) continue;
            var bend = At(lips.x + 26, lips.y - 14);
            var p = Vector2.Lerp(Vector2.Lerp(lips, bend, u), Vector2.Lerp(bend, end, u), u);
            var r = 1.5f + 4.5f * u;
            g.Disc(p.x - r * .8f, p.y + r * .3f, r * .7f + 1, 'k');
            g.Ball(p.x, p.y, r, 'w');
            g.Disc(p.x - r * .8f, p.y + r * .3f, r * .7f, 'w');
        }
    }

    // ふわふわ 踏んで 跳ねちゃお
    public static void Platform(Stage s, float b)
    {
        var g = s.Canvas;
        g.Ramp(0, 135, "bvpo");
        Stars(g, b, 40, b * 5, 70);
        Hills(g, b * 12, 140, 40, 'K', 120);
        Town(g, b * 24, 146, .8f, "KKnK", "nKnK", 'k', 'y');

        // A hop a beat, a cloud under each
        var hop = Mathf.Repeat(b, 1);
        var n = Mathf.FloorToInt(b);
        float Level(int i) => 92 - 16 * Chance(i + 3) - (i > 6 ? 22 : 0);
        var step = 62f;
        var cam = b * step - 84;
        for (var i = -2; i < 10; i++)
        {
            var press = i == n ? Mathf.Exp(-hop * 5) : 0;
            if (i > 7) continue;
            var (x, y) = (i * step - cam, Level(i) + 20 + 5 * press);
            Cloud(g, x, y + 10, 17 + 2 * press, 'w', 'e', 'k');
            g.Cel("petal.face", x + 2, y + 4);
            if (press > .1f) Dust(g, x, y, hop * 2, 20);
        }
        for (var i = 0; i < 9; i++)
        {
            // Stars at the top of every jump
            var x = (i + .5f) * step - cam;
            var y = (Level(i) + Level(i + 1)) / 2 - 38;
            var got = b - i - .5f;
            if (got < 0) g.Star(x, y, 7, 3.4f, 5, .3f * Wave(b), 'k');
            if (got < 0) g.Star(x, y, 5, 2.4f, 5, .3f * Wave(b), 'y');
            else if (got < .8f) g.Print("+100", x, y - 12 * got, 'y', "k");
        }
        var ground = Mathf.Lerp(Level(n), Level(n + 1), hop);
        var high = Hop(hop) * (n == 7 ? 0 : 30);
        if (n == 7) ground = Level(7) - 190 * Mathf.Pow(hop, 1.4f);
        new Witch
        {
            Voice = 'a', Eyes = high > 14 ? "star" : "open", Mouth = "grin", Look = At(2, 0), Hat = high * .12f,
            Left = At(-14, 6 - high * .7f), Right = At(15, 2 - high * .5f),
            LeftFoot = At(-7 - high * .15f, 20 - high * .2f), RightFoot = At(6 + high * .15f, 19 - high * .1f)
        }.Draw(s, 84, ground - high);
        g.Rect(0, 0, 240, 14, 'k');
        g.Print("WITCH*4", 8, 1, 'w', "", align: 0);
        g.Print("SCORE " + ((n + (hop > .5f ? 1 : 0)) * 100 + 1200).ToString("00000"), 120, 1, 'y', "");
        g.Print("WORLD 2-A", 232, 1, 'w', "", align: 1);
    }
}

} // namespace Bloom
