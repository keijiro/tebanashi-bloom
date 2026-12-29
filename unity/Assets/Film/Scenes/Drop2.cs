using UnityEngine;
using static Bloom.Motion;
using static Bloom.Props;

namespace Bloom {

// The great witches give in, from the feet up.
static class Drop2
{
    public static void Feet(Stage s, float b)
    {
        var g = s.Canvas;
        var (n, t) = Dance.Chop(b);
        g.Fill('u');
        g.Stripes(0, 12, 'u', 'v', 0);
        g.Rect(0, 100, 240, 35, 'c');
        g.Rect(0, 98, 240, 2, 'k');
        for (var i = 0; i < 3; i++) g.Rect(0, 106 + i * i * 5, 240, 1, 'k');
        for (var i = 0; i < 3; i++)
        {
            var dye = g.Dress("elder." + "abc"[i]);
            var x = 44 + i * 76;
            // The first one starts alone.
            var joined = b >= i * 1.28f;
            for (var foot = 0; foot < 2; foot++)
            {
                // One foot comes down on the chop, and the other goes up.
                var down = (n + foot) % 2 == 0;
                var lift = !joined ? 0 : down ? Mathf.Exp(-t * 24) : Out(0, .22f, t);
                var fx = x - 15 + foot * 30;
                var out_ = foot * 2 - 1;
                g.Hose(At(fx, 66), At(fx + out_ * 4 * lift, 84), At(fx + out_ * 3, 104 - 12 * lift), 5, 'E', 'e', 4);
                // Pointed boots that curl at the toe
                g.Oval(fx + out_ * 9, 108 - 12 * lift, 14, 6, 'k');
                g.Oval(fx + out_ * 9, 107 - 12 * lift, 13, 5, 'n');
                g.Hose(At(fx + out_ * 20, 108 - 14 * lift), At(fx + out_ * 30, 107 - 18 * lift), At(fx + out_ * 28, 98 - 20 * lift), 1, 'n');
                g.Ball(fx + out_ * 28, 96 - 20 * lift, 2, 'y');
                if (!joined || !down || t > .5f) continue;
                Dust(g, fx + out_ * 14, 115, t * 2, 20);
                if (n % 3 == i) g.Print("とん", fx + out_ * 6, 122 - 6 * Out(0, .2f, t), 'y', "k", true);
            }
            Elder.Bell(g, x, -30, 72 + (joined ? 4 * Mathf.Exp(-t * 6) : 0), 26, 33, (char)dye[(byte)'6'], (char)dye[(byte)'7']);
        }
    }

    public static void Rooftop(Stage s, float b)
    {
        var g = s.Canvas;
        var (n, t) = Dance.Chop(b);
        g.Ramp(0, 135, "knv");
        Stars(g, b, 50);
        for (var i = 0; i < 4; i++)
        {
            // Searchlights
            var a = .5f * Wave(b * .125f + i * .25f);
            var foot = At(30 + i * 60, 120);
            var d = At(Mathf.Sin(a), -Mathf.Cos(a));
            var side = At(d.y, -d.x);
            var ink = "psGy"[(i + n) % 4];
            var beam = g.Layer(2);
            beam.Poly('w', foot + side * 3, foot - side * 3, foot + d * 170 - side * 26, foot + d * 170 + side * 26);
            g.Veil(ink, .34f + .3f * Mathf.Exp(-t * 6), (x, y) => beam[x, y] == 0 ? 0 : 1);
        }
        Town(g, 14, 128, .9f, "Kn", "nk", 'k', 'y');
        g.Rect(0, 112, 240, 23, 'k');
        for (var i = 0; i < 20; i++) g.Rect(i * 13 - 4, 114, 11, 5, i % 2 == 0 ? 'u' : 'r');
        for (var i = 0; i < 4; i++)
        {
            var w = new Witch { Who = "badc"[i], Eyes = n % 8 is 3 or 6 ? "star" : "happy", Mouth = "a" };
            Dance.Vogue(w, b, i * 2);
            w.Draw(s, 33 + i * 58, 91 - 6 * Mathf.Exp(-t * 5));
        }
    }

    // Quick looks around the party
    public static void Glimpses(Stage s, float b)
    {
        var g = s.Canvas;
        var (n, t) = Dance.Chop(b);
        var cut = Mathf.FloorToInt(b);
        var hit = Mathf.Exp(-t * 6);
        switch (cut % 8)
        {
            case 0:
                Cats(g, b, n, hit);
                break;
            case 1:
            case 5:
                g.Rays(120, 68, b * .2f, 9, "rb"[cut / 4 % 2], "ps"[cut / 4 % 2]);
                Portrait(g, "ab"[cut / 4 % 2], b, hit);
                break;
            case 2:
                g.Polka(0, 0, 1, 1, 'Y');
                g.Fill('Y');
                g.Polka(b * 20, 0, 28, 8, 'y');
                var bird = g.Layer();
                bird.Cel("penguin", 30, 30, null, n % 2 == 0);
                g.Paste(bird.Twice().Twice(), 120, 92, 120, 82 - 10 * hit, 1, 1, (n % 2 * 2 - 1) * .16f);
                break;
            case 3:
            case 7:
                Drop1.KickLine(s, b);
                break;
            case 4:
                Drop1.Rosette(s, b);
                break;
            default:
                g.Rays(120, 68, -b * .2f, 9, 't', 'm');
                Portrait(g, 'c', b, hit);
                break;
        }
    }

    static void Cats(Canvas g, float b, int n, float hit)
    {
        g.Checks(b * 20, 0, 24, 'p', 'v');
        var cat = g.Layer();
        cat.Cel("cat.up", 30, 34);
        cat.Rect(21, 20, 7, 4, 's');
        cat.Rect(29, 20, 7, 4, 's');
        cat.Rect(20, 19, 17, 1, 'k');
        g.Paste(cat.Rim('w').Twice().Twice(), 122, 100, 120, 76 - 9 * hit, 1, 1, (n % 2 * 2 - 1) * .1f);
    }

    static void Portrait(Canvas g, char who, float b, float hit)
    {
        var layer = g.Layer();
        new Elder { Who = who, Eyes = "open", Mouth = "smile", Look = At(3 * Wave(b * .5f), 0), Hat = 4 * hit }.Head(layer, 60, 50);
        g.Paste(layer.Rim('w').Twice().Twice(), 240, 164, 120, 76 + 6 * hit, .8f, .8f, .12f * Wave(b));
    }

    // Everybody, great witches and all
    public static void Party(Stage s, float b)
    {
        var g = s.Canvas;
        var (n, t) = Dance.Chop(b);
        var hit = Mathf.Exp(-t * 5);
        g.Rays(120, 60, b * .08f, 12, 'v', 'p');
        g.Rect(0, 104, 240, 31, 'u');
        g.Rect(0, 102, 240, 2, 'k');
        Confetti(g, b * 4, 50, "ywsGp");
        for (var i = 0; i < 3; i++)
        {
            var side = (n + i) % 2 * 2 - 1;
            new Elder
            {
                Who = "abc"[i], Eyes = "happy", Mouth = "smile", Hat = 4 * hit, Look = At(side * 2, 0),
                Left = side > 0 ? At(-24, 0) : At(-19, 18), Right = side > 0 ? At(19, 18) : At(24, 0)
            }.Draw(g, 58 + i * 62 + side * 2, 96 - 5 * hit);
        }
        for (var i = 0; i < 4; i++)
        {
            var w = new Witch { Who = "badc"[i], Eyes = "happy", Mouth = "a" };
            Dance.Vogue(w, b, i);
            w.Draw(s, 27 + i * 62, 111 - 5 * hit);
        }
        // Lights out for the next number
        g.Veil('k', Ramp(3, 4, b));
    }
}

} // namespace Bloom
