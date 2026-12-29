using UnityEngine;
using static Bloom.Motion;
using static Bloom.Props;

namespace Bloom {

// The night sky turns out to be a painted wall. Everything here prepares
// for the one moment when it breaks.
static class Bridge
{
    // The wall that the camera is about to meet. The last shot of the drawn
    // half and the first cubes of the solid half are made from this sheet.
    static void Wall(Canvas g, float b)
    {
        g.Ramp(0, 135, "knnv");
        Stars(g, b, 90, 0, 135);
    }

    // 街の 明かり こんぺいとう
    public static void Lights(Stage s, float b)
    {
        var g = s.Canvas;
        g.Fill('n');
        g.Ramp(0, 60, "kn");
        Stars(g, b, 24, 0, 34);
        for (var row = 0; row < 11; row++)
        {
            // Rows of roofs and lamps, closer together the farther they are
            var depth = row / 10f;
            var y = 40 + 92 * depth * depth + 6 * depth;
            var pitch = 7 + 20 * depth;
            for (var i = 0; i < 40; i++)
            {
                var x = Mathf.Repeat(i * pitch + row * 7 - b * (2 + 9 * depth), 40 * pitch) - 20;
                var seed = i + row * 41;
                if (x > 250 || Chance(seed, 1) < .2f) continue;
                if (row > 2) g.Poly(row % 2 == 0 ? 'K' : 'k', At(x - pitch * .45f, y + pitch * .35f), At(x + 1, y - pitch * .2f), At(x + pitch * .5f, y + pitch * .35f));

                var sweet = b > 4 + Chance(seed) * 3;
                var bob = sweet ? 2 * Wave(b * .5f + Chance(seed, 2)) - 3 * depth : 0;
                if (sweet && row > 6) Candy(g, x, y + bob, row > 8 ? 4 : 2.5f, seed);
                else if (sweet) g.Rect(x - 1, y - 1 + bob, 2 + row / 5, 2 + row / 5, "pYsGw"[seed % 5]);
                else g.Rect(x, y + pitch * .1f, 1 + row / 4, 1 + row / 4, "yYoy"[seed % 4]);
            }
        }

        // The strings are plucked four times. So are the lamps.
        var n = Count(b, 7, 7.28f, 7.5f, 7.78f);
        var pick = At(17, 14 - 12 * Hop(Mathf.Clamp01((b - 6.6f) * 2.5f) * .5f));
        var (hx, hy) = (92f, 62 + 4 * Wave(b * .25f));
        new Witch
        {
            Riding = true, Voice = 'a', Eyes = b > 4 ? n > 2 ? "happy" : "star" : "half", Mouth = n > 2 ? "cat" : "smile", Look = At(1, 2),
            Left = At(-13, 6), Right = b > 6 ? pick : At(13, 6), LeftFoot = At(-3 + 2 * Wave(b * .25f), 20), RightFoot = At(6 + 2 * Wave(b * .25f), 19), Wag = 2 * Wave(b * .5f), Sag = 1
        }.Draw(s, hx, hy);
        for (var i = 0; i < n; i++) Candy(g, hx + 22 + i % 2 * 7, hy + 8 - i * 7 - 3 * Hop(b + i * .3f), 4, i * 3 + 1);
    }

    static void Candy(Canvas g, float x, float y, float r, int seed)
    {
        var ink = "pYsGwP"[seed % 6];
        g.Star(x + .5f, y + .5f, r + 1.6f, r + .2f, 7, seed, 'k');
        g.Star(x + .5f, y + .5f, r + .6f, r - .8f, 7, seed, ink);
        g.Dot(Canvas.Snap(x) - 1, Canvas.Snap(y) - 1, 'w');
    }

    // どこまで 行くの. As far as the wall, it seems.
    public static void Bump(Stage s, float b)
    {
        var g = s.Canvas;
        var climb = 1 - Out(0, 4, b);
        Wall(g, b);
        for (var i = 0; i < 5; i++) Cloud(g, 20 + i * 57, 170 - climb * 90 + i % 2 * 14, 28, 'K', 'n');

        var bump = b - 4;
        // Nothing has ever shaken the sky before.
        var ring = bump > 0 ? 30 * bump : 0;
        if (bump is > 0 and < 2.5f)
            g.Reveal(Inverse(g), (x, y) =>
            {
                var d = Mathf.Max(Mathf.Abs(x / 8 * 8 + 4 - 158), Mathf.Abs(y / 8 * 8 + 4 - 52));
                return d < ring && d > ring - 18 && Chance(x / 8, y / 8) > bump * .4f;
            });

        var fly = Mathf.Min(b / 4, 1);
        var x0 = Mathf.Lerp(-20, 128, fly) - (bump > 0 ? 24 * Out(0, .5f, bump) : 0);
        var y0 = Mathf.Lerp(104, 62, Ease(0, 1, fly)) + (bump > 0 ? 12 * Out(0, .5f, bump) : 0) + 2 * Wave(b * .5f);
        new Witch
        {
            Riding = true, Voice = 'a', Eyes = bump > 0 ? bump < 1 ? "tight" : "wide" : "open", Mouth = bump > 0 ? "o" : "smile", Look = At(2, bump > 1 ? -2 : 0),
            Left = bump is > 0 and < 2 ? At(-18, -12) : At(-13, 4), Right = bump is > 0 and < 2 ? At(18, -12) : At(14, 4), LeftFoot = At(-6, 19), RightFoot = At(1, 20),
            Hat = bump > 0 ? 6 * Mathf.Exp(-bump * 2) : 0, Wag = 2 * Wave(b)
        }.Draw(s, x0, y0);
        Props.Burst(g, 158, 52, bump * 1.3f, 26, 'w', 12, 2);
        if (bump > 0 && bump < 2) g.Print("ごん", 184, 22, 'y', "kw", true, 2, _ => At(0, -10 * (1 - Out(0, .3f, bump))));

        // The flute plays the stars that go around her head.
        for (var i = 0; i < 4 && bump > .5f; i++)
        {
            var a = (b * .5f + i * .25f) * 2 * Mathf.PI;
            g.Star(x0 + 18 * Mathf.Cos(a), y0 - 34 + 5 * Mathf.Sin(a), 4, 1.8f, 5, a, 'y');
        }
        Hole(g, b, bump > 1 ? 1 : 0, 158, 52, bump - 1);
    }

    static Canvas Inverse(Canvas g)
    {
        var layer = g.Layer(5);
        layer.Copy(g);
        layer.Dye(new Costume("knvVEw", "Kvppyk"));
        return layer;
    }

    // Dots that have come off, the light behind them, and the pieces falling
    static void Hole(Canvas g, float b, int count, float x, float y, float fall, bool dark = false)
    {
        for (var i = 0; i < count; i++)
        {
            var a = i * 2.4f;
            var r = 4 * Mathf.Sqrt(i);
            var (u, v) = (Mathf.Floor((x + Mathf.Cos(a) * r) / 4) * 4, Mathf.Floor((y + Mathf.Sin(a) * r * .8f) / 4) * 4);
            g.Rect(u, v, 4, 4, dark ? 'k' : Mathf.Repeat(b * .5f + i * .3f, 1) < .5f ? 'w' : 'Y');
        }
        if (fall is <= 0 or > 3) return;
        g.Rect(x + 9 * fall, y + 90 * fall * fall - 20 * fall, 4, 4, 'n');
        g.Rect(x + 9 * fall, y + 90 * fall * fall - 20 * fall, 4, 1, 'V');
    }

    // Light through the gaps. Beams are given as angle, spread and strength.
    static void Beams(Canvas g, float x, float y, float length, params (float angle, float spread, float power)[] beams)
      => g.Shine(g.Dress("glow"), (u, v) =>
      {
          var (dx, dy) = (u - x, v - y);
          var r = Mathf.Sqrt(dx * dx + dy * dy);
          if (r > length) return 0;
          var a = Mathf.Atan2(dy, dx);
          var sum = 0f;
          foreach (var (angle, spread, power) in beams)
          {
              var off = Mathf.Abs(Mathf.Repeat(a - angle + Mathf.PI, 2 * Mathf.PI) - Mathf.PI);
              if (off < spread) sum += power;
          }
          return sum * (1.15f - r / length);
      });

    // ほうきも 知らない. The broom says so itself.
    public static void Shrug(Stage s, float b)
    {
        var g = s.Canvas;
        Wall(g, b);
        Beams(g, 160, 54, 210, (2.7f + .05f * Wave(b * .25f), .16f, 1.6f));
        Hole(g, b, 1, 158, 52, 0);

        // It answers in the flute's rhythm, bending like a question mark.
        var solo = b - 4.5f;
        var bend = solo < 0 ? 0 : 14 * Wave(solo * .5f) * Mathf.Exp(-Mathf.Max(0, solo - 3));
        var stand = Ease(3.8f, 4.4f, b);
        var (x, y) = (84f, 70 + 3 * Wave(b * .5f));
        var tilt = -.9f * stand;
        new Witch
        {
            Voice = 'a', Eyes = solo > 0 ? "wide" : "half", Look = At(solo > 0 ? 3 : b > 2 ? 0 : 3, solo > 0 ? 0 : b > 2 ? 3 : -1), Mouth = solo > 0 ? "o" : "flat",
            Riding = solo <= -.7f, Sag = 1, Left = At(-12, 5), Right = b < 2 ? At(15, -2) : At(12, 9),
            LeftFoot = At(-4, 20), RightFoot = At(4, 20)
        }.Draw(s, x, y);
        if (solo > -.7f)
        {
            // Standing on a scrap of cloud while her broom talks
            Cloud(g, x, y + 36, 15, 'K', 'n', 'k');
            Broom(g, 146, 100 - 4 * Hop(b), -Mathf.PI / 2 + .2f * Wave(solo * .5f), bend);
            if (solo > 0) g.Print("？", 176, 40 - 4 * Hop(b * 2), 'Y', "kv", true, 2);
        }
    }

    // だから 教えて あげる
    public static void Knock(Stage s, float b)
    {
        var g = s.Canvas;
        Wall(g, b);
        // The vibraphone knocks, and each knock loosens a little more.
        var n = Count(b, 2, 2.5f, 2.78f, 3);
        var hit = n > 0 ? Hit(b, .12f, 2, 2.5f, 2.78f, 3) : 0;
        var holes = 1 + n * 2;
        Beams(g, 160, 54, 220, (2.7f + .05f * Wave(b * .25f), .16f + n * .03f, 1.7f), (1.9f, .05f * n, 1.2f), (-.4f, .03f * n, 1));
        Hole(g, b, holes, 158, 52, b < 2 ? 0 : Mathf.Repeat(b - 2, 2) * .8f);

        var (x, y) = (124f, 66 + 2 * Wave(b * .5f));
        var tell = b >= 4;
        new Witch
        {
            Riding = true, Voice = 'a', Eyes = tell ? "wink" : "open", Mouth = "cat", Look = At(tell ? -2 : 3, tell ? 0 : -1),
            Left = At(-12, 9), Right = tell ? At(14, -10 + 2 * Wave(b)) : At(24 + 5 * hit, -12), Sag = 1 + hit, Wag = (tell ? 3 : 1) * Wave(b * 2)
        }.Draw(s, x, y);
        Props.Burst(g, 156, 54, n > 0 ? (1 - hit) * .9f : 0, 18, 'w', 8, 1);
        for (var i = 0; i < n; i++) g.Print("コン", 178 + i % 2 * 26, 84 - i * 17, 'w', "kv", true, 1);

        // Three plucks, three friends
        for (var i = 0; i < 3; i++)
        {
            var t = b - new[] { 7.28f, 7.5f, 7.78f }[i];
            if (t < -.2f) continue;
            new Witch { Who = "bcd"[i], Riding = true, Eyes = "wide", Look = At(2, 0), Wag = 2 * Wave(b) }
                .Draw(s, Mathf.Lerp(-40, 20 + i * 30, Pop(-.2f, .4f, t)), 116 - i * 26);
        }
    }

    // 指さす 方へ. Seen from behind, so that the wall is what everybody faces.
    public static void Point(Stage s, float b)
    {
        Backdrop(s.Canvas, b);
        for (var i = 0; i < 4; i++) Pointer(s, i, b);
    }

    // One arm goes up on each step of the strings.
    public static void Pointer(Stage s, int i, float b)
    {
        var roll = Roll(b) * Ramp(0, 12, b);
        var shout = b - 12;
        var x = 33 + i * 58;
        var up = Pop(0, .5f, b - i * 2);
        var aim = (At(118, 46) - At(x, 98)).normalized * 27;
        var hand = Vector2.Lerp(At(i < 2 ? 13 : -13, 9), aim + At(0, 2), up);
        var hop = shout is > 0 and < .9f ? 7 * Hop(shout / .9f) : 0;
        new Witch
        {
            Who = "badc"[i], Rear = true, Riding = true, Hat = shout > 0 ? 4 * Mathf.Exp(-shout * 2) : roll * 2, Head = At(0, up > .5f ? -1 : 0),
            Left = i < 2 ? At(-12, 8) : hand, Right = i < 2 ? hand : At(12, 8), Sag = shout > 0 ? 0 : roll * 2, Wag = shout > 1.2f ? 0 : 2 * Wave(b)
        }.Draw(s, x, 98 - hop + (shout > 0 ? 0 : Mathf.Round(Wave(b * .5f + i * .2f))));
    }

    // あっち！ The song holds its breath, and so does the light.
    public static void There(Stage s, float b)
    {
        Point(s, b + 12);
        var gone = Ramp(1.2f, 1.7f, b);
        for (var i = 0; i < 3; i++)
        {
            var t = b - new[] { 0, .28f, .5f }[i];
            if (t < 0 || gone >= 1) continue;
            s.Canvas.Print("あっち"[i].ToString(), 78 + i * 42, 12 - 9 * Hop(Mathf.Clamp01(t * 2) * .999f) + 170 * gone * gone, 'y', "krw", true, 3);
        }
    }

    // How hard the snare is hammering on the sky
    static float Roll(float b) => b < 8 ? Beat(b * 2, .3f) : b < 12 ? Beat(b * 4, .3f) : 0;

    // Without the four of them this is the sheet the solid wall is cut from.
    public static void Backdrop(Canvas g, float b)
    {
        Wall(g, 0);
        // The strings climb by steps.
        var step = Count(b, 0, 2, 4, 6, 8, 10, 11, 12);
        var hush = Ramp(12.9f, 13.4f, b);
        var power = Ramp(0, 12, b);
        var pull = b < 12 ? Mathf.Round(power * power * 3 * Wave(b * 8)) : 0;

        if (hush < 1)
        {
            var beams = new (float, float, float)[9];
            for (var i = 0; i < beams.Length; i++)
                beams[i] = (i * .7f + .06f * Wave(b * .25f + i * .3f) + .3f, .05f + .12f * power, step > i * 5 % 8 ? 1 + 1.6f * power + .5f * Roll(b) : 0);
            Beams(g, 120 + pull, 46, (80 + 200 * power) * (1 - hush), beams);
        }
        Hole(g, b, 7 + (int)(Mathf.Min(b, 12) * 2.6f) + (b > 8 ? (int)((Mathf.Min(b, 12) - 8) * 7) : 0), 118 + pull, 44, 0, hush >= 1);
        for (var i = 0; i < 14 && b < 13.4f; i++)
        {
            // Chips of night keep raining down.
            var t = Mathf.Repeat(b * .5f + Chance(i), 1.2f);
            if (Chance(i, 1) < power) g.Rect(120 + (Chance(i, 2) - .5f) * 60 + (Chance(i, 3) - .5f) * 90 * t, 46 + 120 * t * t - 20 * t, 4, 4, i % 2 == 0 ? 'n' : 'K');
        }
        g.Shake(pull * .7f, 0);
    }
}

} // namespace Bloom
