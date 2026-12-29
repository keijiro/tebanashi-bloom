using UnityEngine;
using static Bloom.Motion;
using static Bloom.Props;

namespace Bloom {

static class Chorus1
{
    // 手ばなしブルーム, three times over
    public static void Hook1(Stage s, float b)
    {
        var g = s.Canvas;
        g.Rays(120, 90, b * .06f, 12, 's', 'S');
        Hills(g, b * 6, 130, 18, 'G');
        Town(g, b * 14, 138);
        Confetti(g, b * 4, 40, "yprwG");
        Dance.Line(s, b, 88);
        Lettering.Hook(g, b, 120, 7);
    }

    public static void Hook2(Stage s, float b)
    {
        var g = s.Canvas;
        g.Fill('p');
        g.Polka(b * 10, b * 5, 26, 6, 'P');
        g.Disc(120, 66, 62 + 4 * Beat(b), 'w');
        g.Disc(120, 66, 58 + 4 * Beat(b), 'y');
        // Around the clock
        for (var i = 0; i < 4; i++)
        {
            var a = (b * .125f + i * .25f) * 2 * Mathf.PI;
            var w = new Witch { Who = "badc"[i], Voice = 'a', Riding = true, Mouth = "grin" };
            Dance.Pose(w, b);
            var (x, y) = (120 + 74 * Mathf.Sin(a), 72 - 26 * Mathf.Cos(a));
            w.Draw(s, x, y);
            Dance.Claps(g, b, x, y - 32);
        }
        Lettering.Hook(g, b, 120, 108, 2, "kw", 'y', 'w');
    }

    public static void Hook3(Stage s, float b)
    {
        var g = s.Canvas;
        g.Checks(b * 12, b * 6, 20, 'm', 'M');
        for (var i = 0; i < 5; i++) Flower(g, 20 + i * 50, 24 + i % 2 * 86, 19 + 3 * Beat(b), b * .3f + i, "wpowp"[i], 'y', 6, true);
        // One in front, three behind
        for (var i = 0; i < 3; i++)
        {
            var w = new Witch { Who = "bdc"[i], Voice = 'a', Riding = true, Mouth = "grin" };
            Dance.Pose(w, b, .1f);
            w.Draw(s, 46 + i * 74, 72 - 4 * Hop(b));
        }
        var layer = g.Layer();
        s.Canvas = layer;
        var lead = new Witch { Voice = 'a', Riding = true, Mouth = "grin" };
        Dance.Pose(lead, b);
        lead.Draw(s, 120, 74);
        s.Canvas = g;
        g.Paste(layer.Rim('w').Twice(), 240, 148, 120, 88 - 5 * Hop(b));
        Dance.Claps(g, b, 120, 22);
        Lettering.Hook(g, b, 120, 108, 2, "kw", 'y', 'p');
    }

    // 両手が 空いた. Where the hands have been, there are rainbows.
    public static void Hands(Stage s, float b)
    {
        var g = s.Canvas;
        var open = b - 1.5f;
        g.Rays(120, 74, -b * .08f, 10, open < 0 ? 'o' : 'y', open < 0 ? 'y' : 'Y');
        Props.Burst(g, 120, 74, open * .7f, 130, 'w', 20, 3);

        // Off the stick, around and over the hat, then a wave to the crowd
        const float Reach = 27, Low = 1.95f, Top = .12f;
        var middle = At(120, 84 - 4 * Hop(b));
        var swing = Mathf.Lerp(Low, Top, Out(.1f, .6f, open));
        var angle = Mathf.LerpUnclamped(swing, 1, Pop(.65f, 1.15f, open));
        var wave = .16f * Wave(b) * Ramp(1, 1.4f, open);
        if (open > .1f) Rainbow(g, middle, Reach * 2 + 9, swing > Top + .02f ? swing : 0, Low);

        Vector2 Hand(int side)
        {
            var a = angle - side * wave;
            return Vector2.Lerp(At(side * 8, 9), At(side * Mathf.Sin(a), -Mathf.Cos(a)) * Reach, Ramp(0, .1f, open));
        }
        var layer = g.Layer();
        s.Canvas = layer;
        new Witch
        {
            Eyes = open < 0 ? "open" : "star", Mouth = "grin", Riding = true, Hat = open < 0 ? 0 : 3 * Beat(b),
            Left = Hand(-1), Right = Hand(1), Sag = 2 * Beat(b), Wag = 2 * Wave(b)
        }.Draw(s, 60, 42);
        s.Canvas = g;
        g.Paste(layer.Twice(), 120, 84, middle.x, middle.y);

        for (var i = 0; i < 8 && open > .65f; i++)
        {
            // Nothing in either of them
            var palm = middle + Hand(i % 2 * 2 - 1) * 2;
            var a = i * 1.7f;
            Sparkle(g, palm.x + 17 * Mathf.Cos(a), palm.y + 15 * Mathf.Sin(a), Mathf.Repeat(open * 1.2f - i * .125f, 1), "wp"[i / 4]);
        }
    }

    // From the stick on both sides up to where the hands have got to
    static void Rainbow(Canvas g, Vector2 center, float radius, float high, float low)
    {
        const string Inks = "kroyGsvk";
        const int Band = 3;
        for (var y = 0; y < g.Height; y++)
            for (var x = 0; x < g.Width; x++)
            {
                var d = At(x, y) - center;
                var depth = radius - d.magnitude;
                var a = Mathf.Atan2(Mathf.Abs(d.x), -d.y);
                if (depth > -1 && depth < (Inks.Length - 2) * Band + 1 && a >= high && a <= low)
                    g.Dot(x, y, Inks[Mathf.FloorToInt(depth / Band) + 1]);
            }
    }

    // アイスも 持てる
    public static void Ice(Stage s, float b)
    {
        var g = s.Canvas;
        g.Stripes(b * 8, 16, 'M', 'w', 1);
        Cloud(g, 34, 135, 30, 'P', 'p');
        Cloud(g, 206, 135, 34, 'P', 'p');
        var n = Mathf.Clamp((int)(b * 2) + 1, 0, 7);
        var lean = 9 * Wave(b * .25f);
        new Witch
        {
            Riding = true, Eyes = b < 1.8f ? "wide" : "star", Mouth = "cat", Look = At(b < 1.8f ? 0 : 1.5f * Wave(b * .5f), -1),
            Left = At(-19, 0), Right = At(19, 0), Elbow = 5, Sag = 1 + 3 * Hit(b, .15f, 0, .5f, 1, 1.5f, 2, 2.5f, 3), Wag = 2 * Wave(b),
            LeftFoot = At(-5, 20), RightFoot = At(5, 20)
        }.Draw(s, 120, 92 + 2 * Hop(b));

        for (var side = -1; side <= 1; side += 2)
        {
            var (x, y) = (120 + side * 19, 90 + 2 * Hop(b));
            g.Poly('k', At(x - 9, y - 12), At(x + 10, y - 12), At(x + 1, y + 11));
            g.Poly('C', At(x - 7, y - 11), At(x + 8, y - 11), At(x + 1, y + 8));
            g.Line(At(x - 5, y - 9), At(x + 2, y + 2), 'c');
            g.Line(At(x + 5, y - 9), At(x - 2, y + 2), 'c');
            for (var i = 0; i < n; i++)
            {
                // A scoop on every eighth, and the tower keeps its balance.
                var t = b - i * .5f;
                var drop = 60 * (1 - Out(0, .22f, t));
                var squash = Hit(t, .12f, .22f);
                var sx = x + side * 2 + lean * i * i * .05f * side;
                var sy = y - 17 - i * 10 - drop + (t < .22f ? 0 : 2 * squash);
                g.Oval(sx, sy, 10 + 2 * squash, 8 - 2 * squash, 'k');
                g.Oval(sx, sy, 9 + 2 * squash, 7 - 2 * squash, "pYmVoPs"[(i + (side > 0 ? 3 : 0)) % 7]);
                g.Rect(sx - 5, sy - 4, 4, 2, 'w');
            }
            if (b > 3.4f) g.Ball(x + side * 2 + lean * 49 * .05f * side, y - 92 + 30 * (1 - Out(3.4f, 3.6f, b)), 4, 'r');
        }
    }

    // きみとも つなぐ
    public static void Join(Stage s, float b)
    {
        var g = s.Canvas;
        g.Ramp(0, 135, "sSP");
        Cloud(g, 40 - b * 4, 126, 26);
        Cloud(g, 190 - b * 4, 132, 34);
        Cloud(g, 130 - b * 2, 36, 12);
        var near = Out(.2f, 1.5f, b);
        var y = 68 + 3 * Wave(b * .5f);
        // Two pairs meet, then the pairs meet each other.
        var pair = 24 + 12 * (1 - near);
        for (var i = 0; i < 4; i++)
        {
            var half = i < 2 ? -1 : 1;
            var side = i % 2 * 2 - 1;
            var x = 120 + half * (58 + 110 * (1 - near)) + side * pair;
            var far = At(side * 13, -8 + 4 * Wave(b));
            var hold = At(-side * Mathf.Min(pair, 29), 5);
            var touch = i is 1 or 2 && b > 2.4f;
            var outer = touch ? At(side * 34, 5) : far;
            new Witch
            {
                Who = "badc"[i], Voice = 'a', Riding = true, Eyes = b > 1.5f ? "happy" : "open", Mouth = "grin", Look = At(-side * 2, 0),
                Left = side < 0 ? outer : hold, Right = side < 0 ? hold : outer, Elbow = 5,
                LeftFoot = At(-4 + 3 * Wave(b * .5f), 20), RightFoot = At(4 + 3 * Wave(b * .5f), 20), Sag = Beat(b), Wag = 2 * Wave(b)
            }.Draw(s, x, y + 3 * Wave(b * .5f + i * .15f));
        }
        for (var i = 0; i < 9; i++)
        {
            var t = b - 1.5f - i * .25f;
            if (t > 0 && t < 2) g.Cel("heart", 62 + i % 3 * 58 + 5 * Wave(t + i * .3f), 64 - t * 30);
        }
        Props.Burst(g, 62, 72, (b - 1.5f) * 1.5f, 22, 'w', 10, 1);
        Props.Burst(g, 178, 72, (b - 1.5f) * 1.5f, 22, 'w', 10, 1);
        Props.Burst(g, 120, 72, (b - 2.5f) * 1.5f, 26, 'w', 10, 1);
    }

    // 月まで ぱっぱ
    public static void Moon(Stage s, float b)
    {
        var g = s.Canvas;
        g.Ramp(0, 135, "nvp");
        Stars(g, b, 70, b * 6);
        var rise = Out(0, 1.4f, b);
        var slap = Hit(b, .16f, 1.5f, 2, 3, 3.5f);
        var (mx, my) = (120, 66 + 90 * (1 - rise));
        g.Disc(mx, my, 47 + 2 * slap, 'Y');
        g.Oval(mx, my, 43 + 3 * slap, 43 - 2 * slap, 'y');
        g.Disc(mx - 24, my + 22, 5, 'o');
        g.Disc(mx + 28, my - 20, 6, 'o');
        g.Disc(mx + 18, my + 28, 3, 'o');
        g.Cel(b > 1.5f ? "moon.awake" : "moon.face", mx, my - 2 * slap);

        // The moon has hands too. They were only waiting to be asked.
        for (var i = 0; i < 2; i++)
        {
            var side = i * 2 - 1;
            var hit = Hit(b, .2f, i == 0 ? 1.5f : 3, i == 0 ? 2 : 3.5f);
            var on = i == 0 ? b is > 1.2f and < 2.6f : b is > 2.7f and < 4.2f;
            var arrive = Out(i * .4f, 1.4f + i * .4f, b);
            var x = mx + side * Mathf.Lerp(150, 78, arrive);
            var y = 74 + 40 * (1 - arrive) - 4 * Hop(b);
            var reach = on ? 1 - hit * .1f : .5f;
            var palm = At(mx + side * 53, my + 2);
            g.Hose(At(mx + side * 40, my + 12), At(mx + side * 50, my + 18), At(mx + side * (on ? 52 : 47), my + (on ? 2 : 14)), 2, 'y');
            g.Ball(mx + side * (on ? 52 : 47), my + (on ? 1 : 14), 4, 'w');
            var touch = palm - At(x, y) + At(side * 5, 0);
            var idle = At(-side * 14, -10 + 3 * Wave(b));
            var hand = Vector2.Lerp(idle, touch, on ? .4f + .6f * hit : 0) * 1;
            new Witch
            {
                Who = "ab"[i], Riding = true, Mouth = "grin", Eyes = on ? "happy" : "open", Look = At(-side * 2, -1),
                Left = side < 0 ? At(-14, -12) : hand, Right = side < 0 ? hand : At(14, -12), Sag = Beat(b), Wag = 2 * Wave(b)
            }.Draw(s, x, y);
            for (var j = 0; j < 2; j++)
                Props.Burst(g, palm.x, palm.y, (b - (i == 0 ? 1.5f : 3) - j * .5f) * 1.8f, 24, 'w', 10, 2);
        }
        for (var i = 0; i < 4; i++)
        {
            var t = b - new[] { 1.5f, 2, 3, 3.5f }[i];
            if (t < 0) continue;
            var side = i < 2 ? -1 : 1;
            g.Print(i % 2 == 0 ? "ぱっ" : "ぱ", 120 + side * (82 + i % 2 * 12), 18 - 6 * Out(0, .3f, t) + i % 2 * 12, "yp"[i / 2], "kw", true);
        }
    }

    // ハンドル？ そんなの 知らない
    public static void Wheel(Stage s, float b)
    {
        var g = s.Canvas;
        var toss = b - 3.5f;
        g.Stripes(-b * 26, 20, 'S', 's', .5f);
        Cloud(g, 60 - b * 6, 132, 40);
        Cloud(g, 200 - b * 6, 138, 44);

        var puzzled = toss < 0;
        var x = 104 - 14 * Ease(0, .5f, toss);
        var y = 66 - 3 * Hop(b);

        // Somebody else has never seen one either.
        var friend = Out(1.7f, 2.2f, b) * (1 - Ease(3.4f, 3.8f, b));
        if (friend > 0)
        {
            new Witch { Who = 'd', Riding = true, Eyes = "wide", Look = At(-2, 1), Left = At(-12, 8), Right = At(12, 8), Wag = 2 * Wave(b) }
                .Draw(s, 270 - 78 * friend, 76 + 2 * Wave(b * .5f));
            g.Print("？", 210, 22 - 3 * Hop(b), 'b', "kw", true, 2);
        }

        new Witch
        {
            Riding = true, Eyes = puzzled ? b > 2 ? "half" : "wide" : b > 5 ? "wink" : "happy", Mouth = puzzled ? "flat" : "cat", Brow = puzzled ? "worry" : null,
            Look = At(puzzled ? 0 : 2, puzzled ? 2 : 0), Head = At(puzzled ? Wave(b * .25f) : 0, 0),
            Left = puzzled ? At(-16, 24) : At(-17, 2 + 3 * Wave(b)), Right = puzzled ? At(16, 24) : Vector2.Lerp(At(16, 24), At(18, -14), Out(0, .3f, toss)),
            Sag = 1 + Beat(b), Wag = 2 * Wave(b), Hat = 3 * Hit(b, .2f, 0, 3.5f)
        }.Draw(s, x, y);

        // It drops in like something from a car, and leaves the same way.
        var drive = b - 5;
        if (puzzled)
        {
            var wheel = At(x, y + 29 - 110 * (1 - Pop(0, .6f, b)));
            Ring(g, wheel.x, wheel.y, 17, .5f * Wave(b * .5f));
            if (b > .5f) for (var i = -1; i <= 1; i += 2) Witch.Hand(g, wheel + At(i * 17 * Mathf.Cos(.3f), i * 17 * .5f * Wave(b * .5f)));
            g.Print("？", x - 38, 24 - 3 * Hop(b), 'r', "kw", true, 2);
        }
        else if (drive < 0) Ring(g, x + 10 + toss * 70, 88 - 105 * toss + 62 * toss * toss, 17, toss * 7);
        for (var i = 0; i < 3 && toss > 0; i++) Dust(g, x + 24 + i * 16, 70 - i * 18, toss - i * .12f, 14);
        if (drive < 0) return;

        // Somebody has a use for it.
        var car = 280 - drive * 104;
        Cloud(g, car, 124 - 2 * Hop(b * 2), 19, 'P', 'p', 'k');
        g.Cel("cat.sit", car + 6, 110 - 2 * Hop(b * 2), null, true);
        Ring(g, car - 13, 104 - 2 * Hop(b * 2), 8, drive * 2);
        for (var i = 0; i < 4; i++) Dust(g, car + 26 + i * 10, 124, Mathf.Repeat(b * 2 + i * .25f, 1), 9);
    }

    static void Ring(Canvas g, float x, float y, float r, float turn)
    {
        for (var pass = 0; pass < 2; pass++)
            for (var i = 0; i < 90; i++)
            {
                var a = i * 2 * Mathf.PI / 90 + turn;
                var w = r > 10 ? 2 : 1;
                g.Disc(x + Mathf.Cos(a) * r, y + Mathf.Sin(a) * r, pass == 0 ? w + 1 : w, pass == 0 ? 'k' : i / 15 % 2 == 0 ? 'r' : 'u');
            }
        for (var i = 0; i < 3; i++)
        {
            var a = (i / 3f + .083f) * 2 * Mathf.PI + turn;
            g.Line(At(x, y), At(x + Mathf.Cos(a) * (r - 2), y + Mathf.Sin(a) * (r - 2)), 'k', 3);
        }
        g.Ball(x, y, r * .26f, 'y');
    }

    // 風まで 笑う
    public static void Wind(Stage s, float b)
    {
        var g = s.Canvas;
        g.Ramp(0, 135, "msM");
        var laugh = b >= 1.5f;
        for (var i = 0; i < 6; i++)
        {
            // Curls of air
            var x = 280 - Mathf.Repeat(b * 46 + i * 58, 340);
            var y = 20 + i * 41 % 100;
            g.Hose(At(x + 60, y), At(x + 20, y + 6), At(x, y), 0, 'w', rim: '\0');
            g.Hose(At(x, y), At(x - 14, y - 6), At(x - 4, y - 11), 0, 'w', rim: '\0');
            g.Hose(At(x - 4, y - 11), At(x + 5, y - 9), At(x, y - 5), 0, 'w', rim: '\0');
        }
        for (var i = 0; i < 3; i++)
        {
            var t = Out(i * .3f, 1.2f + i * .3f, b);
            var ha = laugh ? 4 * Hop(b * 4 + i * .3f) : 0;
            var (x, y) = (Mathf.Lerp(290, new[] { 196, 150, 210 }[i], t), new[] { 34, 74, 104 }[i] - ha);
            g.Cel("gust", x, y);
        }
        for (var i = 0; i < 2; i++)
            new Witch
            {
                Who = "ad"[i], Voice = 'a', Riding = true, Eyes = laugh ? "happy" : "tight", Mouth = laugh ? "grin" : "wavy", Head = At(-1, 0),
                Left = At(-19 - 2 * Wave(b * 2), -6 + 3 * Wave(b * 1.5f)), Right = At(5, -12 + 3 * Wave(b * 1.5f)), Hat = 2 + 2 * Wave(b),
                LeftFoot = At(-12, 15 + 2 * Wave(b * 2)), RightFoot = At(-5, 18 + 2 * Wave(b * 2 + .3f)), Wag = 2 * Wave(b * 3), Sag = 1
            }.Draw(s, 52 + i * 34 - 6 * Wave(b * .25f), 58 + i * 40 + 3 * Wave(b * .5f + i * .5f));
    }

    // 帽子も 飛んだ, 気にしない
    public static void Hats(Stage s, float b)
    {
        var g = s.Canvas;
        var calm = b >= 4.5f;
        if (calm) g.Rays(120, 100, b * .07f, 12, 'o', 'y');
        else
        {
            g.Fill('s');
            g.Polka(-b * 60, b * 8, 30, 7, 'S');
        }
        var laugh = b - 6.5f;
        for (var i = 0; i < 4; i++)
        {
            var x = 33 + i * 58;
            var gone = b - 2 - i * .13f;
            var y = 92 + i % 2 * 5 - 3 * Hop(b);
            var shrug = calm ? Out(4.5f, 4.8f, b) : 0;
            var ha = laugh > 0 ? 3 * Hop(b * 4 + i * .4f) : 0;
            new Witch
            {
                Who = "badc"[i], Voice = 'a', Riding = true, Bare = gone > 0, Hat = 3 * Mathf.Abs(Wave(b * 2)) * Ramp(0, 2, b),
                Eyes = laugh > 0 ? "happy" : calm ? "shut" : gone > 0 ? "wide" : "open", Mouth = calm ? "cat" : "o",
                Look = At(0, gone > 0 && !calm ? -2 : 0),
                Left = calm ? At(-16, 2 - 4 * shrug) : gone > 0 ? At(-9, -19) : At(-12, -14),
                Right = calm ? At(16, 2 - 4 * shrug) : gone > 0 ? At(9, -19) : At(12, -14), Elbow = calm ? 8 : 3,
                Sag = Beat(b), Wag = 2 * Wave(b)
            }.Draw(s, x, y - ha);
            if (gone <= 0) continue;
            // Up, over and away
            var r = gone * 1.3f;
            g.Cel("hat", x + gone * 34 + 9 * Wave(gone * .6f), y - 18 - gone * 42 + 9 * Wave(gone * .5f), 1, 1, r, g.Dress("badc"[i].ToString()));
        }
    }

    // ほうきの 先に, 花が 咲く
    public static void Tip(Stage s, float b)
    {
        var g = s.Canvas;
        var travel = Ease(.5f, 7.4f, b);
        var cam = travel * 620;
        g.Ramp(0, 135, "bsSP");
        for (var i = 0; i < 9; i++) Cloud(g, i * 97 - cam * .35f, 40 + i * 37 % 60, 9 + i * 5 % 11);
        for (var i = 0; i < 6; i++) Cloud(g, i * 190 - cam * 1.4f + 60, 142, 34 + i * 7 % 12);

        // A very long broom. Along it: its owner, passengers, and the end.
        var y0 = 88f;
        for (var x = 0; x < 240; x++)
        {
            var u = x + cam;
            if (u < 62 || u > 770) continue;
            var y = y0 + 3 * Mathf.Sin(u * .02f + b);
            g.Rect(x, y - 1, 1, 6, 'k');
            g.Rect(x, y, 1, 2, 'C');
            g.Rect(x, y + 2, 1, 2, 'c');
        }
        g.Cel("broom.tail", 66 - cam, y0 + 1);
        new Witch
        {
            Voice = 'a', Eyes = b < 1.5f ? "open" : "wide", Look = At(2, 0), Mouth = "smile",
            Left = At(-11, 8), Right = At(20, -4), LeftFoot = At(-3, 20), RightFoot = At(5, 20)
        }.Draw(s, 110 - cam, y0 - 11);
        for (var i = 0; i < 4; i++)
            Flower(g, 210 + i * 34 - cam, y0 - 3 - 2 * Hop(b + i * .25f), 5 + i, .2f * Wave(b + i), "wpyo"[i], 'y');
        g.Cel(b * 2 % 2 < 1 ? "cat.run1" : "cat.run2", 390 - cam + 24 * Wave(b * .25f), y0 - 1);
        g.Cel("penguin", 470 - cam, y0 - 3 * Hop(b));
        for (var i = 0; i < 3; i++) g.Cel("note", 530 + i * 22 - cam, y0 - 6 - 4 * Hop(b + i * .33f));

        var bud = b >= 6 ? Pop(6, 6.8f, b) : .6f;
        Bud(g, 774 - cam, y0 + 1 + 3 * Mathf.Sin(774 * .02f + b), 8 + 5 * bud + Beat(b), 0);
    }

    static void Bud(Canvas g, float x, float y, float r, float open)
    {
        for (var i = -1; i <= 1; i += 2) Petal(g, x, y, r * 1.5f, r * .8f, i * (1 + .3f * open) + .4f, 'g');
        for (var i = 2; i >= 0; i--)
            Petal(g, x + 1, y, r * 2, r * 1.3f, (i - 1) * (.35f + open) + .3f, "pPp"[i]);
    }

    public static void Bloom(Stage s, float b)
    {
        var g = s.Canvas;
        // One size up on each syllable: は な が さ く
        var n = Motion.Count(b, 0, 1, 2, 3, 4.5f);
        var t = b - new[] { 0, 0, 1, 2, 3, 4.5f }[Mathf.Max(n, 0)];
        var grow = n - 1 + Pop(0, .5f, t);
        g.Rays(120, 68, b * .05f, 14, "SSYyoo"[n], "ssyopr"[n]);

        if (n < 4) Props.Burst(g, 120, 68, t * .8f, 60 + n * 10, 'w', 14, 2);
        g.Rect(0, 65, 120, 7, 'k');
        g.Rect(0, 66, 120, 3, 'C');
        g.Rect(0, 69, 120, 2, 'c');
        var shake = n < 4 ? Mathf.Round(Wave(b * 5)) * .6f : 0;
        if (n < 4)
        {
            Bud(g, 120 + shake, 68, 11 + grow * 5, grow * .04f);
            return;
        }

        // In full bloom it takes over the frame, and the drop starts inside.
        var r = (n == 4 ? 48 : 74) * Pop(0, .6f, t) + (n == 4 ? 0 : 110 * Mathf.Pow(Ramp(4.8f, 7, b), 3));
        BigFlower(g, 120, 68, r, b * .12f, b);
        for (var i = 0; i < 26; i++)
        {
            var a = Chance(i) * 2 * Mathf.PI;
            var d = (b - 3) * (20 + 40 * Chance(i, 1)) + r * .7f;
            Flower(g, 120 + Mathf.Cos(a) * d, 68 + Mathf.Sin(a) * d, 6, a + b, "wPyV"[i % 4]);
        }
    }

    public static void BigFlower(Canvas g, float x, float y, float r, float angle, float b)
    {
        for (var ring = 0; ring < 3; ring++)
            for (var i = 0; i < 8; i++)
            {
                var a = angle * (ring % 2 == 0 ? 1 : -1) + (i + ring * .5f) * Mathf.PI / 4;
                var len = r * (1.25f - ring * .27f) * (1 + .05f * Wave(b * .5f + i * .25f));
                Petal(g, x, y, len, len * .62f, a, "rpP"[ring], 'k');
            }
        g.Ball(x, y, r * .34f, 'y');
        if (r > 30) g.Cel("petal.face", x, y, r / 30, r / 30, .1f * Wave(b * .5f));
    }
}

} // namespace Bloom
