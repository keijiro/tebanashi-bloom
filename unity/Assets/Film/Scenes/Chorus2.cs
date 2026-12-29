using UnityEngine;
using static Bloom.Motion;
using static Bloom.Props;

namespace Bloom {

// The sun goes down in the first half. The second half is night.
static class Chorus2
{
    static void Sea(Canvas g, float b, float y, string glints)
    {
        g.Rect(0, y, 240, 135 - y, 'n');
        for (var i = 0; i < 46; i++)
        {
            // Light on the water spreads out toward the viewer.
            var depth = Chance(i, 1);
            var w = 4 + 16 * depth;
            var x = 120 + (Chance(i) - .5f) * (50 + 130 * depth) + 3 * Wave(b * .25f + Chance(i, 2));
            g.Rect(x - w / 2, y + 1 + depth * (133 - y), w, 1, glints[i % glints.Length]);
        }
    }

    public static void Sunset(Stage s, float b)
    {
        var g = s.Canvas;
        g.Ramp(0, 100, "nvpo");
        Stars(g, b, 30, 0, 40);
        g.Disc(120, 96, 50 + 2 * Beat(b), 'o');
        g.Disc(120, 96, 45 + 2 * Beat(b), 'y');
        for (var i = 0; i < 4; i++) g.Rect(60, 92 - i * i * 3 - i * 5, 120, 4 - i, 'o');
        Sea(g, b, 97, "oyop");
        Dance.Line(s, b, 78);
        Lettering.Hook(g, b, 120, 6);
    }

    // 両手が 空いた, so there are shadows to cast
    public static void Shadows(Stage s, float b)
    {
        var g = s.Canvas;
        g.Rays(120, 66, b * .04f, 12, 'o', 'r');
        g.Disc(120, 66, 60, 'y');
        g.Disc(120, 66, 56, 'Y');
        var act = b - 1.5f;
        var turn = act < 1 ? 0 : act < 2 ? 1 : 2;
        var pop = act < 0 ? 0 : Pop(0, .3f, act - turn);
        var layer = g.Layer();
        if (act >= 0)
        {
            if (turn == 0) Fox(layer, 120, 68, Hop(b * 2));
            else if (turn == 1) Dove(layer, 120, 62, Wave(b));
            else
            {
                layer.Disc(104, 54, 17, 'u');
                layer.Disc(136, 54, 17, 'u');
                layer.Poly('u', At(88, 60), At(152, 60), At(120, 96));
                layer.Rect(104, 50, 34, 14, 'u');
            }
            g.Paste(layer, 120, 68, 120, 66 - (turn == 1 ? 5 * Hop(b) : 0), pop, pop);
        }

        for (var i = 0; i < 2; i++)
        {
            var side = i * 2 - 1;
            var meet = act >= 0;
            var near = At(-side * 16, -16 + 3 * Wave(b * 2));
            new Witch
            {
                Who = "ac"[i], Voice = 'a', Eyes = meet ? "happy" : "open", Mouth = "grin", Look = At(-side * 2, meet ? -2 : 0),
                Left = meet ? side < 0 ? At(4, -22) + At(0, 2 * Wave(b * 2)) : near : At(-12, 6),
                Right = meet ? side < 0 ? near : At(-4, -22) + At(0, 2 * Wave(b * 2)) : At(12, 6)
            }.Draw(s, 120 + side * 88, 106 - 3 * Hop(b));
        }
        if (act >= 0) g.Print(new[] { "コン", "ぱたぱた", "すき" }[turn], 120 + (turn == 0 ? 62 : 0), turn == 0 ? 28 : 8, 'w', "kr", true);
    }

    static void Fox(Canvas g, float x, float y, float bark)
    {
        // Two fingers for ears, three for the snout, and a wrist
        g.Poly('u', At(x - 2, y - 14), At(x + 6, y - 46), At(x + 12, y - 14));
        g.Poly('u', At(x + 12, y - 14), At(x + 28, y - 42), At(x + 26, y - 6));
        g.Poly('u', At(x - 6, y - 16), At(x + 26, y - 14), At(x + 30, y + 10), At(x + 24, y + 50), At(x - 2, y + 50), At(x - 6, y + 8));
        g.Poly('u', At(x + 2, y - 18), At(x - 36, y - 6 - 3 * bark), At(x - 34, y - 1 - 3 * bark), At(x + 2, y + 2));
        g.Poly('u', At(x + 2, y - 4), At(x - 32, y + 3 + 4 * bark), At(x - 30, y + 8 + 4 * bark), At(x + 2, y + 12));
        g.Disc(x + 3, y - 8, 2, 'Y');
    }

    static void Dove(Canvas g, float x, float y, float flap)
    {
        for (var side = -1; side <= 1; side += 2)
        {
            var tip = y - 18 - 26 * flap;
            g.Poly('u', At(x + side * 3, y - 6), At(x + side * 30, tip - 6), At(x + side * 54, tip + 4), At(x + side * 40, tip + 14), At(x + side * 24, y + 10), At(x + side * 3, y + 14));
        }
        g.Oval(x, y + 6, 9, 16, 'u');
        g.Disc(x, y - 14, 8, 'u');
        g.Poly('u', At(x + 5, y - 18), At(x + 17, y - 14), At(x + 5, y - 10));
    }

    // ラッパも 吹ける
    public static void Parade(Stage s, float b)
    {
        var g = s.Canvas;
        g.Ramp(0, 110, "nvpo");
        Stars(g, b, 30, 0, 50);
        Town(g, b * 20, 112, 1.1f, "VPeV", "vnur", 'k', 'y');
        g.Rect(0, 108, 240, 27, 'K');
        g.Rect(0, 107, 240, 2, 'k');
        for (var i = 0; i < 9; i++) g.Rect(270 - Mathf.Repeat(b * 34 + i * 32, 288), 120, 16, 2, 'v');

        var blow = b >= 1.78f ? Hop(Mathf.Min(1, (b - 1.78f) * .5f) * .5f) : 0;
        var honk = Hit(b, .2f, 1.78f, 2, 2.5f, 3, 3.5f) * (b < 1.78f ? 0 : 1);
        for (var i = 0; i < 4; i++)
        {
            // Left, right, left, right
            var who = "dcba"[i];
            var x = 34 + i * 54;
            var t = b + i * .5f;
            var step = Mathf.Repeat(t, 2) < 1;
            var y = 88 - 3 * Hop(b);
            var w = new Witch
            {
                Who = who, Eyes = who == 'a' ? "tight" : "happy", Mouth = who == 'a' ? "u" : "grin", Look = At(2, who == 'a' ? -1 : 0), Hat = 2 * Beat(b),
                LeftFoot = step ? At(-3, 13) : At(-6, 20), RightFoot = step ? At(6, 20) : At(8, 13)
            };
            switch (who)
            {
                case 'a':
                    (w.Left, w.Right) = (At(9, 0), At(16, -2));
                    if (b < 1.7f) (w.Eyes, w.Mouth) = ("wink", "smile");
                    break;
                case 'b':
                    (w.Left, w.Right) = (At(-9, 4 + 6 * Hop(b * 2)), At(9, 4 + 6 * Hop(b * 2 + .5f)));
                    break;
                case 'c':
                    var crash = 16 * Mathf.Abs(Wave(b * .5f));
                    (w.Left, w.Right) = (At(-4 - crash, 0), At(4 + crash, 0));
                    break;
                default:
                    (w.Left, w.Right) = (At(-12, 8), At(14, -18 + 3 * Wave(b * 2)));
                    break;
            }
            w.Draw(s, x, y);
            if (who == 'a')
            {
                var stretch = 1 + .3f * honk;
                g.Cel("trumpet", x + 5, y - 3, stretch, 1 + .35f * honk, -.18f - .1f * blow);
                Props.Burst(g, x + 30 * stretch, y - 9, (b - 1.78f) % .5f * 2, b < 1.78f ? 0 : 20, 'w', 9, 1);
            }
            else if (who == 'b')
            {
                g.Box(x - 13, y + 10, 26, 15, 'r');
                g.Rect(x - 12, y + 10, 24, 3, 'W');
                for (var j = 0; j < 4; j++) g.Line(At(x - 10 + j * 6, y + 14), At(x - 7 + j * 6, y + 22), 'y');
            }
            else if (who == 'c')
            {
                var gap = 4 + 16 * Mathf.Abs(Wave(b * .5f));
                for (var side = -1; side <= 1; side += 2)
                {
                    g.Oval(x + side * gap, y, 4, 9, 'k');
                    g.Oval(x + side * gap, y, 3, 8, 'y');
                }
                Props.Burst(g, x, y, Mathf.Repeat(b, 1) * 2.4f, 18, 'y', 8, 1);
            }
            else
            {
                var pole = At(x + 14, y - 18 + 3 * Wave(b * 2));
                g.Line(pole + At(0, 14), pole + At(4, -24), 'k', 2);
                for (var j = 0; j < 22; j++) g.Rect(pole.x + 4 - j, pole.y - 24 + 2 * Mathf.Sin(j * .4f - b * 5), 1, 14, j / 4 % 2 == 0 ? 'w' : 'G');
            }
        }
        for (var i = 0; i < 7; i++)
        {
            var t = b - 1.78f - i * .28f;
            if (t > 0) g.Cel("note", 226 - 40 * t * Chance(i), 62 - t * 26 + 5 * Wave(t + i * .3f));
        }
        g.Cel(b % 1 < .5f ? "cat.run1" : "cat.run2", 118, 130);
        g.Cel("penguin", 88, 131 - 2 * Hop(b * 2));
    }

    // きみとも 踊る
    public static void Waltz(Stage s, float b)
    {
        var g = s.Canvas;
        g.Fill('n');
        for (var i = 0; i < 46; i++)
        {
            // Specks from the mirror ball sweep the room.
            var u = Mathf.Repeat(Chance(i) + b * .09f, 1);
            var (x, y) = (120 + (u - .5f) * 330, 8 + 84 * Chance(i, 1) + 8 * Mathf.Abs(u - .5f));
            g.Oval(x, y, 3 + 4 * Mathf.Abs(u - .5f), 2, "psyV"[i % 4]);
        }
        for (var y = 92; y < 135; y++)
            for (var x = 0; x < 240; x++)
            {
                // The floor in perspective
                var z = 900f / (y - 78);
                var k = Mathf.FloorToInt((x - 120) * z / 190 + 50) + Mathf.FloorToInt(z * .14f + 20);
                g.Dot(x, y, (k + Mathf.FloorToInt(b)) % 2 == 0 ? 'p' : 'v');
            }
        g.Rect(0, 91, 240, 2, 'k');
        g.Line(At(120, 0), At(120, 14), 'E');
        g.Ball(120, 24, 11, 'E');
        for (var i = 0; i < 24; i++)
            if (Chance(i, (int)(b * 4)) > .4f) g.Rect(112 + i % 6 * 3, 16 + i / 6 * 4, 2, 3, i % 3 == 0 ? 'w' : 's');

        for (var pair = 0; pair < 2; pair++)
        {
            var spin = b >= 1.5f ? (b - 1.5f) * .5f + pair * .25f : pair * .25f;
            var a = spin * 2 * Mathf.PI;
            var cx = 66 + pair * 108 + 6 * Wave(b * .25f);
            var reach = 22;
            for (var order = 0; order < 2; order++)
            {
                // Whoever is farther away goes first.
                var i = Mathf.Sin(a) > 0 ? order : 1 - order;
                var side = i == 0 ? 1 : -1;
                var (x, z) = (Mathf.Cos(a) * reach * side, Mathf.Sin(a) * side);
                var y = 94 + 6 * z - 3 * Hop(b * 2);
                var toward = At(-x * .9f, 6 - 5 * z);
                new Witch
                {
                    Who = pair == 0 ? "ba"[i] : "dc"[i], Voice = 'a', Eyes = "happy", Mouth = "grin", Look = At(-Mathf.Cos(a) * side * 3, 0),
                    Left = toward + At(-4, 0), Right = toward + At(4, 0), Hat = 2 * Hop(b),
                    LeftFoot = At(-5 + 3 * Wave(b), 20), RightFoot = At(5 + 3 * Wave(b), 20 - 5 * Hop(b * 2))
                }.Draw(s, cx + x, y);
            }
        }
        for (var i = 0; i < 6; i++)
        {
            var t = b - 1.5f - i * .4f;
            if (t > 0 && t < 2) g.Cel("heart", 40 + i * 32, 66 - 24 * t);
        }
    }

    // Four riders pass the moon. The claps switch the lights on.
    public static void Eclipse(Stage s, float b)
    {
        var g = s.Canvas;
        g.Ramp(0, 135, "knv");
        Stars(g, b, 80, b * 3, 130);
        g.Disc(120, 70, 58, 'y');
        g.Disc(120, 70, 55, 'Y');
        g.Disc(94, 92, 7, 'y');
        g.Disc(148, 44, 9, 'y');
        g.Disc(150, 96, 5, 'y');

        var layer = g.Layer();
        s.Canvas = layer;
        Dance.Line(s, b, 82, 54);
        s.Canvas = g;
        layer.Rim('~');
        var bar = Mathf.Repeat(b, 4);
        var lit = bar >= 3 && Hit(bar, .3f, 3, 3.5f) > .35f;
        for (var y = 0; y < g.Height; y++)
            for (var x = 0; x < g.Width; x++)
            {
                var c = (char)layer[x, y];
                if (c != 0) g.Dot(x, y, c == '~' ? 'V' : lit ? c : 'k');
            }
        Town(g, b * 10, 146, .8f, "kknk", "knkk", 'k', 'y');
        Lettering.Hook(g, b, 120, 6, 2, "kw", 'y', 's');
    }

    // 月まで ぱっぱ, this time in the sense of salt and pepper
    public static void Season(Stage s, float b)
    {
        var g = s.Canvas;
        g.Ramp(0, 135, "knv");
        Stars(g, b, 60);
        var sneeze = b - 4;
        var shake = sneeze > 0 ? 5 * Mathf.Exp(-sneeze * 5) * Wave(b * 10) : 0;
        var my = 146 + shake;
        g.Disc(120, my, 74, 'y');
        g.Disc(120, my, 70, 'Y');
        g.Disc(84, my - 22, 7, 'y');
        g.Disc(160, my - 34, 5, 'y');
        g.Cel(b < 1.5f ? "moon.face" : "moon.awake", 120, my - 34);
        for (var i = 0; i < 2; i++)
        {
            var side = i * 2 - 1;
            float first = i == 0 ? 1.5f : 3;
            var shaking = b >= first - .4f && b < first + 1;
            var dip = Hit(b, .15f, first, first + .5f) * (b < first ? 0 : 1);
            var (x, y) = (120 + side * 66, 40 + 3 * Wave(b * .5f + i * .5f) + 90 * (1 - Out(i * .3f, 1.2f + i * .3f, b)));
            var hand = shaking ? At(-side * 22, -6 + 9 * dip) : At(-side * 17, -8);
            new Witch
            {
                Who = "ab"[i], Riding = true, Eyes = shaking ? "happy" : "open", Mouth = "cat", Look = At(-side * 2, 1),
                Left = side < 0 ? At(-14, 2) : hand, Right = side < 0 ? hand : At(14, 2), Wag = 2 * Wave(b), Sag = Beat(b)
            }.Draw(s, x, y);
            var tip = At(x, y) + hand;
            g.Box(tip.x - 4, tip.y - 1, 9, 11, i == 0 ? 's' : 'p');
            g.Rect(tip.x - 3, tip.y + 7, 7, 2, 'w');
            for (var j = 0; j < 2; j++)
                for (var k = 0; k < 24; k++)
                {
                    var t = b - first - j * .5f;
                    if (t < 0 || t > 2) continue;
                    var fall = At(tip.x + (Chance(k, j) - .5f) * 14 * (1 + t * 2), tip.y + 12 + 40 * t * t + 14 * t * Chance(k, 2));
                    if (fall.y < 118) g.Rect(fall.x, fall.y, 2 + k % 2, 2 + k % 2, "ywpS"[k % 4]);
                    else if (k % 3 == 0) Sparkle(g, fall.x, 90 + 20 * Chance(k), Mathf.Repeat(t * 2, 1), 'w');
                }
            g.Print("ぱっ", 120 + side * 104, 60, "sp"[i], "kw", true, 1, _ => At(b < first ? float.NaN : 0, -8 * Out(0, .3f, b - first)));
            g.Print("ぱ", 120 + side * 98, 78, "sp"[i], "kw", true, 1, _ => At(b < first + .5f ? float.NaN : 0, -8 * Out(0, .3f, b - first - .5f)));
        }
    }

    // お手本？ そんなの 知らない
    public static void Textbook(Stage s, float b)
    {
        var g = s.Canvas;
        g.Stripes(0, 18, 'K', 'v', 1);
        var deface = b - 3.5f;
        var fold = b - 5;

        new Elder
        {
            Who = 'a', Eyes = deface > 0 ? "wide" : "open", Mouth = deface > 0 ? "ah" : "sad", Slump = 0,
            Look = fold > 0 ? At(4, -3) : At(3, 0), Left = At(-10, 26), Right = fold > 0 ? At(20, 14) : At(26, 8), Hat = deface > 0 ? 4 * Mathf.Exp(-deface * 3) : 0
        }.Draw(g, 38, 116);

        var page = g.Layer();
        Page(page, b, deface);
        if (fold < 0)
        {
            var drop = -100 * (1 - Pop(0, .5f, b));
            g.Paste(page, 0, drop + (deface > 0 ? Mathf.Round(Wave(b * 8)) * .5f : 0));
        }
        else if (fold < .5f)
        {
            // Two folds, on the beat of the fold
            var k = 1 - Ease(0, .5f, fold);
            g.Paste(page, 146, 62, 146, 62, k, .3f + .7f * k, -.5f * (1 - k));
        }
        else
        {
            var t = fold - .5f;
            var (x, y) = (146 + 20 * t + 26 * t * t, 66 - 28 * t + 12 * Wave(t * .7f));
            g.Poly('k', At(x - 40, y - 6), At(x + 36, y), At(x - 36, y + 18));
            g.Poly('W', At(x - 37, y - 4), At(x + 32, y), At(x - 28, y + 6));
            g.Poly('e', At(x - 28, y + 6), At(x + 32, y), At(x - 34, y + 15));
            g.Cel(b * 4 % 2 < 1 ? "mini.a" : "mini.b", x - 8, y - 2, g.Dress("a"));
            Dust(g, 146, 70, t, 40);
        }

        for (var i = 0; i < 3; i++)
        {
            var show = Pop(3.4f + i * .15f, 4 + i * .15f, b);
            if (b < 3.4f + i * .15f) continue;
            var (x, y) = (108 + i * 46, 146 - 42 * show);
            var scribble = fold < 0 ? At(4 * Wave(b * 3 + i * .3f), 4 * Wave(b * 4 + i * .4f)) : Vector2.zero;
            new Witch
            {
                Who = "bcd"[i], Eyes = fold > 0 ? "happy" : "open", Mouth = "grin", Look = At(0, fold > 0 ? 0 : -2),
                Left = fold > 0 ? At(-14, -14 + 3 * Wave(b)) : At(-12, 8), Right = fold > 0 ? At(14, -14 - 3 * Wave(b)) : At(12, -16) + scribble
            }.Draw(s, x, y);
            if (fold < 0) g.Line(At(x + 12, y - 16) + scribble, At(x + 18, y - 26) + scribble, "rsG"[i], 3);
        }
    }

    static void Page(Canvas g, float b, float deface)
    {
        g.Box(84, 10, 124, 92, 'W');
        g.Rect(85, 11, 122, 15, 't');
        g.Print("お手本", 146, 13, 'W', "");
        // Both hands on the stick, eyes front, no fun
        g.Print("○", 100, 30, 'r', "");
        g.Disc(146, 48, 8, 'E');
        g.Poly('E', At(134, 42), At(158, 42), At(146, 26));
        g.Rect(141, 56, 11, 16, 'E');
        g.Rect(112, 72, 70, 3, 'c');
        g.Line(At(146, 58), At(166, 71), 'E', 3);
        g.Line(At(146, 58), At(126, 71), 'E', 3);
        g.Rect(142, 75, 4, 12, 'E');
        g.Rect(149, 75, 4, 12, 'E');
        for (var i = 0; i < 2; i++)
        {
            g.Line(At(180 - i * 68, 60), At(172 - i * 52, 68), 'r', 2);
            g.Rect(92 + i * 88, 88, 24, 2, 'e');
            g.Rect(92 + i * 88, 93, 20, 2, 'e');
        }
        if (deface <= 0) return;

        var n = (int)(deface * 6) + 1;
        if (n > 0) g.Line(At(136, 52), At(142, 50), 'r', 2);
        if (n > 0) g.Line(At(150, 50), At(156, 52), 'r', 2);
        if (n > 1) Flower(g, 106, 44, 9, b, 'p');
        if (n > 2) g.Cel("heart", 188, 42);
        if (n > 3) for (var i = 0; i < 24; i++) g.Rect(120 + i * 2, 80 + 4 * Mathf.Sin(i * .9f), 2, 2, 's');
        if (n > 4) g.Cel("eyes.star", 146, 53);
        if (n > 5) g.Print("てきとう", 178, 30, 'v', "", true);
        if (n > 6) Flower(g, 186, 74, 10, -b, 'y', 'r');
    }

    // Half time. The title is up among the stars.
    public static void Drift(Stage s, float b)
    {
        var g = s.Canvas;
        g.Ramp(0, 135, "knnv");
        Stars(g, b, 90, b * 2);
        var layer = g.Layer();
        layer.Print("手ばなしブルーム", 120, 20, 'w', "", true);
        for (var y = 0; y < 16; y++)
            for (var x = 0; x < 80; x++)
            {
                if (layer[80 + x, 20 + y] == 0) continue;
                var t = b - x / 10 * .37f;
                if (t < 0) continue;
                var (u, v) = (14 + x * 2.68f, 10 + y * 2.9f + 1.5f * Wave(b * .25f + x * .02f));
                var glint = Mathf.Repeat(b * .5f + Chance(x, y), 1) < .1f || t < .25f;
                g.Rect(u, v, 2, 2, glint ? 'w' : x < 40 ? 'y' : 'p');
                if (glint) g.Cel("spark.small", u, v);
            }
        for (var i = 0; i < 4; i++)
            new Witch
            {
                Who = "badc"[i], Voice = 'a', Riding = true, ArmsBehind = true, Eyes = i == 2 ? "shut" : "happy", Mouth = "smile",
                Left = At(-13, -5), Right = At(13, -5), Elbow = 6, Head = At(0, Mathf.Round(Wave(b * .25f + i * .2f))),
                LeftFoot = At(3 + 2 * Wave(b * .25f), 19), RightFoot = At(11 + 2 * Wave(b * .25f), 15), Sag = 1, Wag = 2 * Wave(b * .5f)
            }.Draw(s, 33 + i * 58, 100 + 4 * Wave(b * .25f + i * .17f));
    }

    // 風まで 笑う
    public static void Gale(Stage s, float b)
    {
        var g = s.Canvas;
        g.Ramp(0, 135, "nbs");
        Stars(g, b, 50, -b * 20);
        var laugh = b >= 1.5f;
        var layer = g.Layer();
        layer.Cel("gust", 60, 34);
        var ha = laugh ? 5 * Hop(b * 4) : 0;
        g.Hose(At(190, 96), At(240, 100 + 8 * Wave(b * .5f)), At(280, 60), 26, 'w');
        g.Paste(layer.Twice().Twice(), 240, 136, Mathf.Lerp(330, 174, Out(0, 1.2f, b)), 74 - ha, 1.1f, 1.1f, .05f * Wave(b * .5f));
        for (var i = 0; i < 8; i++)
        {
            var x = 120 - Mathf.Repeat(b * 90 + i * 37, 150);
            g.Rect(x, 14 + i * 15, 22, 1, 'S');
        }
        for (var i = 0; i < 4; i++)
        {
            var a = (b * .6f + i * .25f) * 2 * Mathf.PI;
            g.Cel("mini.b", 62 + 38 * Mathf.Cos(a), 66 + 36 * Mathf.Sin(a), 1, 1, a + Mathf.PI / 2, g.Dress("badc"[i].ToString()));
        }
        if (laugh)
            for (var i = 0; i < 6; i++)
            {
                var t = Mathf.Repeat((b - 1.5f) * .7f + i / 6f, 1);
                g.Print("は", 118 - 110 * t, 20 + 86 * Chance(i) + 6 * Wave(t * 2), "wyS"[i % 3], "k", true);
            }
    }

    // 帽子も 飛んだ: gone south for the winter
    public static void Flock(Stage s, float b)
    {
        var g = s.Canvas;
        g.Ramp(0, 135, "knv");
        Stars(g, b, 70);
        var calm = b >= 4.5f;
        if (calm) g.Rays(120, 96, b * .05f, 10, 'n', 'K');
        g.Disc(188, 36, 26, 'y');
        g.Disc(188, 36, 23, 'Y');
        for (var i = 0; i < 9; i++)
        {
            // A wedge of hats, flapping their brims
            var rank = (i + 1) / 2;
            var t = b - 2;
            if (t < 0) break;
            var x = 96 + t * 40 - rank * 17;
            var y = 54 - t * 9 + (i % 2 == 0 ? 1 : -1) * rank * 9 + 2 * Wave(b * .5f + i * .2f);
            var flap = 1 + .35f * Wave(b * 2 + i * .15f);
            g.Cel("hat", x, y + 16, .62f, .62f * flap, .12f, g.Dress("abcd"[i % 4].ToString()));
        }
        var laugh = b - 6.5f;
        for (var i = 0; i < 4; i++)
        {
            var x = 33 + i * 58;
            var ha = laugh > 0 ? 3 * Hop(b * 4 + i * .4f) : 0;
            var y = 100 + i % 2 * 4 - 3 * Hop(b * .5f) - ha;
            var gone = b >= 2;
            var shrug = calm ? Out(4.5f, 4.8f, b) : 0;
            new Witch
            {
                Who = "badc"[i], Voice = 'a', Riding = true, Bare = gone, Hat = gone ? 0 : 3 * Mathf.Abs(Wave(b * 2)),
                Eyes = laugh > 0 ? "happy" : calm ? "shut" : gone ? "wide" : "open", Mouth = calm ? "cat" : "o", Look = At(gone && !calm ? 1 : 0, gone && !calm ? -2 : 0),
                Left = calm ? At(-16, 2 - 4 * shrug) : At(-12, gone ? -6 : -14), Right = calm ? At(16, 2 - 4 * shrug) : At(12, gone ? -6 : -14),
                Elbow = calm ? 8 : 3, Wag = 2 * Wave(b), Sag = Beat(b)
            }.Draw(s, x, y);
            if (!calm) continue;
            // Something else will do.
            var top = y - 14 - 40 * (1 - Pop(4.5f + i * .12f, 5.1f + i * .12f, b));
            switch (i)
            {
                case 0:
                    g.Box(x - 9, top - 13, 18, 14, 'w');
                    g.Hose(At(x + 9, top - 10), At(x + 17, top - 8), At(x + 9, top - 3), 0, 'w');
                    g.Rect(x - 6, top - 8, 12, 3, 'r');
                    break;
                case 1:
                    g.Cel(b % 1 < .5f ? "cat.sit" : "cat.blink", x + 2, top + 2);
                    break;
                case 2:
                    Flower(g, x, top - 7, 14, .2f * Wave(b * .5f), 'p', 'y', 6, true);
                    break;
                default:
                    g.Poly('k', At(x - 10, top + 2), At(x + 11, top + 2), At(x + 1, top - 21));
                    g.Poly('C', At(x - 8, top + 1), At(x + 9, top + 1), At(x + 1, top - 18));
                    g.Oval(x, top + 1, 12, 5, 'k');
                    g.Oval(x, top + 1, 11, 4, 'P');
                    break;
            }
        }
    }

    // ほうきの 先に
    public static void Tips(Stage s, float b)
    {
        var g = s.Canvas;
        g.Ramp(0, 135, "knv");
        Stars(g, b, 90, 0, 135);
        var reach = Ease(0, 7, b);
        var glow = b > 4 ? 14 * Ramp(4, 9, b) + 2 * Beat(b) : 0;
        g.Disc(120, 64, glow * 2, 'v');
        g.Disc(120, 64, glow * 1.4f, 'p');
        for (var i = 0; i < 4; i++)
        {
            // From the four corners to one point
            var (sx, sy) = (i % 2 * 2 - 1, i / 2 * 2 - 1);
            var home = At(120 + sx * 100, 64 + sy * 58);
            var tip = Vector2.Lerp(home, At(120 + sx * 15, 64 + sy * 10), reach);
            var back = At(120 + sx * 330, 64 + sy * 200);
            g.Stick(tip, (tip + back) / 2 + At(0, 3 * Wave(b * .5f + i * .25f)), back);
            var a = Mathf.Atan2(-sx, sy);
            for (var j = 1; j >= -1; j--)
                Petal(g, tip.x, tip.y, 13 + Beat(b), 9, a + j * .4f, "pwyV"[i]);
            for (var j = -1; j <= 1; j += 2) Petal(g, tip.x, tip.y, 8, 5, a + j * 1.2f, 'g');
        }
        for (var i = 0; i < 4; i++)
        {
            var (sx, sy) = (i % 2 * 2 - 1, i / 2 * 2 - 1);
            var come = Ease(.4f + i * .4f, 3 + i * .5f, b);
            new Witch { Who = "badc"[i], Eyes = b > 5 ? "star" : "open", Mouth = b > 5 ? "o" : "smile", Look = At(-sx * 2, -sy) }
                .DrawHead(s, 120 + sx * (150 - 62 * come), 74 + sy * 38 + 2 * Wave(b * .5f + i * .25f));
        }
        for (var i = 0; i < 12; i++)
        {
            var t = Mathf.Repeat(b * .25f + Chance(i), 1);
            var a = Chance(i, 1) * 2 * Mathf.PI;
            // Light gathers at the buds.
            if (b > 3) g.Rect(120 + Mathf.Cos(a) * 70 * (1 - t), 64 + Mathf.Sin(a) * 50 * (1 - t), 2, 2, 'Y');
        }
    }

    // 花が 咲く, as fireworks
    public static void Fireworks(Stage s, float b)
    {
        var g = s.Canvas;
        g.Ramp(0, 100, "knn");
        Stars(g, b, 60, 0, 90);
        // は な が さ く
        var onsets = new[] { 0, 1, 2, 3, 4.5f };
        var spots = new[] { At(52, 46), At(188, 40), At(86, 26), At(154, 58), At(120, 52) };
        var flash = b < 0 ? 0 : Hit(b, .3f, onsets);
        for (var i = 0; i < 5; i++)
        {
            var t = b - onsets[i];
            var p = spots[i];
            var rise = Ramp(-1, 0, t);
            if (t < 0)
            {
                if (rise > 0) for (var j = 0; j < 6; j++) g.Dot((int)(p.x + Wave(rise * 3 + j * .1f)), (int)Mathf.Lerp(110, p.y, rise) + j * 3, "wyyooo"[j]);
                continue;
            }
            var size = (i == 4 ? 58 : 34) * Out(0, .7f, t);
            var fade = Ramp(1.6f, 3.4f, t) * (i == 4 ? .5f : 1);
            for (var ring = 0; ring < 3; ring++)
            {
                var n = 10 + ring * 2;
                var r = size * (1 - ring * .3f);
                for (var j = 0; j < n; j++)
                {
                    if (Chance(j, ring + i) < fade) continue;
                    var a = 2 * Mathf.PI * (j + ring * .5f) / n;
                    var d = At(Mathf.Sin(a), -Mathf.Cos(a));
                    var q = p + d * r + At(0, 7 * fade);
                    if (fade < .3f) Petal(g, p.x + d.x * r * .45f, p.y + d.y * r * .45f, r * .5f, r * .26f, a, new[] { "pPw", "ywo", "sSw", "GMw", "rpY" }[i][ring], '\0');
                    else g.Rect(q.x, q.y, 2, 2, new[] { "pPw", "ywo", "sSw", "GMw", "rpY" }[i][ring]);
                }
            }
            if (fade < .5f)
            {
                g.Ball(p.x, p.y, size * .2f, 'y');
                if (i == 4) g.Cel("petal.face", p.x, p.y);
            }
        }

        Sea(g, b, 100, flash > .4f ? "pyws" : "vvpv");
        for (var i = 0; i < 4; i++)
            new Witch
            {
                Who = "badc"[i], Rear = true, Left = At(-15, -13 + 4 * Wave(b * .5f + i * .2f)), Right = At(15, -13 - 4 * Wave(b * .5f + i * .2f)), Riding = true,
                Wag = 2 * Wave(b), Head = At(0, -Mathf.Round(flash))
            }.Draw(s, 33 + i * 58, 104 + 2 * Wave(b * .5f + i * .2f));
    }
}

} // namespace Bloom
