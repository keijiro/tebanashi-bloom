using UnityEngine;
using static Bloom.Motion;

namespace Bloom {

// Things that more than one scene needs.
static class Props
{
    // Puffs on a common base line, so the underside stays flat.
    public static void Cloud(Canvas g, float x, float y, float size, char ink = 'w', char shade = 'e',
                             char rim = '\0')
    {
        void Puffs(char c, float grow, float lift)
        {
            void Puff(float dx, float r)
              => g.Disc(x + dx * size, y - r * size - lift, r * size + grow - lift * .5f, c);

            Puff(-1.05f, .38f);
            Puff(-.5f, .62f);
            Puff(.15f, .82f);
            Puff(.78f, .55f);
            Puff(1.2f, .3f);
            g.Rect(x - 1.05f * size, y - .5f * size - lift, 2.25f * size, .5f * size + grow, c);
        }

        if (rim != '\0') Puffs(rim, 1, 0);
        Puffs(shade, 0, 0);
        Puffs(ink, 0, Mathf.Max(1, size * .12f));
    }

    // Four rays that open and close again within one unit of time.
    public static void Sparkle(Canvas g, float x, float y, float t, char c = 'w')
    {
        if (t <= 0 || t >= 1) return;
        var size = Hop(t);
        g.Cel(size > .75f ? "spark.big" : size > .4f ? "spark.mid" : "spark.small", x, y, new Costume("w", c.ToString()));
    }

    // Impact lines around a point.
    public static void Burst(Canvas g, float x, float y, float t, float radius, char c, int count = 12, int width = 2)
    {
        if (t <= 0 || t >= 1) return;
        var (near, far) = (radius * (.4f + .6f * Out(0, 1, t)), radius * (.4f + .6f * Out(0, .5f, t)));
        for (var i = 0; i < count; i++)
        {
            var d = At(Mathf.Cos(2 * Mathf.PI * i / count), Mathf.Sin(2 * Mathf.PI * i / count));
            if (far - near > .5f) g.Line(At(x, y) + d * near, At(x, y) + d * far, c, width);
        }
    }

    // Dust kicked up by a landing or a take-off.
    public static void Dust(Canvas g, float x, float y, float t, float size, char c = 'w')
    {
        if (t <= 0 || t >= 1) return;
        for (var i = 0; i < 6; i++)
        {
            var side = i % 2 * 2 - 1;
            var r = size * .4f * (1 - t) * (.6f + Chance(i) * .8f);
            g.Disc(x + side * size * (.3f + .5f * Chance(i, 1)) * (.3f + Out(0, 1, t)),
                   y - size * .5f * Chance(i, 2) * Out(0, 1, t), r, c);
        }
    }

    public static void Flower(Canvas g, float x, float y, float r, float angle, char petal, char heart = 'y',
                              int petals = 5, bool face = false, char rim = 'k')
    {
        for (var pass = rim == '\0' ? 0 : 1; pass >= 0; pass--)
            for (var i = 0; i < petals; i++)
            {
                var a = angle + 2 * Mathf.PI * i / petals;
                g.Disc(x + Mathf.Sin(a) * r * .62f, y - Mathf.Cos(a) * r * .62f, r * .4f + pass,
                       pass == 1 ? rim : petal);
            }
        if (rim != '\0') g.Disc(x, y, r * .36f + 1, rim);
        g.Disc(x, y, r * .36f, heart);
        if (face) g.Cel("petal.face", x, y);
    }

    // One petal, or a leaf: a lens from its root.
    public static void Petal(Canvas g, float x, float y, float length, float width, float angle, char c, char rim = 'k')
    {
        if (length < 1) return;
        var (d, n) = (At(Mathf.Sin(angle), -Mathf.Cos(angle)), At(Mathf.Cos(angle), Mathf.Sin(angle)));
        for (var pass = rim == '\0' ? 0 : 1; pass >= 0; pass--)
        {
            var p = new Vector2[20];
            for (var i = 0; i < p.Length; i++)
            {
                var a = 2 * Mathf.PI * i / p.Length;
                // Widest beyond the middle
                var along = .5f - .5f * Mathf.Cos(a);
                var across = Mathf.Sin(a) * Mathf.Pow(along, .35f);
                p[i] = At(x, y) + d * (along * (length + pass) - pass * .5f) + n * across * (width / 2 + pass);
            }
            g.Poly(pass == 1 ? rim : c, p);
        }
    }

    // Any angle, for brooms with nobody on them. The point is the binding.
    public static void Broom(Canvas g, float x, float y, float angle, float bend = 0, bool near = false)
    {
        if (near)
        {
            var layer = g.Layer(6);
            Broom(layer, 120, 68, angle, bend);
            g.Paste(layer.Twice(), 240, 136, x, y);
            return;
        }
        var d = At(Mathf.Cos(angle), Mathf.Sin(angle));
        var n = At(-d.y, d.x);
        var p = At(x, y);
        g.Stick(p, p + d * 26 + n * bend, p + d * 46);
        g.Cel("broom.tail", x, y, 1, 1, angle);
    }

    // A row of gabled houses. The same index always builds the same house.
    public static void Town(Canvas g, float shift, float ground, float tall = 1, string walls = "WYPM",
                            string roofs = "rvtop", char rim = 'k', char glass = 's')
    {
        const int Pitch = 27;
        var first = Mathf.FloorToInt(shift / Pitch) - 1;
        for (var i = first; i < first + Canvas.FrameWidth / Pitch + 4; i++)
        {
            var x = Canvas.Snap(i * Pitch - shift);
            var w = 20 + (int)(Chance(i) * 10);
            var h = (14 + Chance(i, 1) * 22) * tall;
            var roof = 9 + Chance(i, 2) * 10;
            var top = ground - h;
            var wall = walls[(int)(Chance(i, 3) * walls.Length)];
            var tile = roofs[(int)(Chance(i, 4) * roofs.Length)];

            if (Chance(i, 5) > .4f) g.Box(x + w * .7f, top - roof * .8f, 6, roof, wall, rim);
            g.Rect(x - 1, top, w + 2, h + 40, rim);
            g.Rect(x, top, w, h + 40, wall);
            g.Poly(rim, At(x - 5, top + 2), At(x + w * .5f, top - roof - 2), At(x + w + 6, top + 2));
            g.Poly(tile, At(x - 2, top + 1), At(x + w * .5f, top - roof), At(x + w + 3, top + 1));
            for (var j = 0; j < 2; j++)
                if (Chance(i * 2 + j, 6) > .25f)
                {
                    g.Box(x + w * (.25f + .5f * j) - 3, top + 5, 6, 7, glass, rim);
                    g.Rect(x + w * (.25f + .5f * j) - 2, top + 8, 4, 1, rim);
                }
        }
    }

    public static void Couch(Canvas g, float x, float y, float w)
    {
        g.Box(x + 8, y, w - 16, 44, 'r');
        g.Rect(x + 10, y + 2, w - 20, 3, 'p');
        for (var i = 0; i < 6; i++) g.Ball(x + 28 + i * (w - 56) / 5, y + 14, 1, 'y');
        g.Box(x + 6, y + 40, w - 12, 12, 'r');
        g.Rect(x + 8, y + 42, w - 16, 2, 'p');
        for (var i = 0; i < 2; i++)
        {
            g.Box(x + i * (w - 18), y + 22, 18, 32, 'r');
            g.Rect(x + 3 + i * (w - 18), y + 24, 12, 3, 'p');
            g.Rect(x + 6 + i * (w - 18), y + 54, 6, 5, 'k');
        }
    }

    public static void Hills(Canvas g, float shift, float y, float height, char ink, float pitch = 90)
    {
        for (var x = 0; x < Canvas.FrameWidth; x++)
        {
            var u = (x + shift) / pitch;
            var h = Mathf.Sin(u * 2 * Mathf.PI) * .6f + Mathf.Sin(u * 5.1f + 1) * .4f;
            g.Rect(x, y - height * (.5f + .5f * h), 1, Canvas.FrameHeight, ink);
        }
    }

    // Stars twinkle out of step with one another.
    public static void Stars(Canvas g, float beat, int count = 60, float shift = 0, int bottom = 110)
    {
        for (var i = 0; i < count; i++)
        {
            var x = Mathf.Repeat(Chance(i) * Canvas.FrameWidth - shift * (.5f + Chance(i, 2)), Canvas.FrameWidth);
            var y = Chance(i, 1) * bottom;
            var phase = Mathf.Repeat(beat * .25f + Chance(i, 3), 1);
            if (i % 9 == 0 && phase < .3f) g.Cel("spark.small", x, y, new Costume("w", "Y"));
            else g.Dot((int)x, (int)y, phase < .15f ? 'w' : Chance(i, 4) > .5f ? 'V' : 'E');
        }
    }

    public static void Confetti(Canvas g, float t, int count, string inks, float speed = 14)
    {
        for (var i = 0; i < count; i++)
        {
            var fall = t * speed * (.7f + .6f * Chance(i, 1)) + Chance(i, 2) * 160;
            var x = Chance(i) * 260 - 10 + 6 * Wave(t * .4f + Chance(i, 3));
            // A slip of paper shows its edge twice in every turn.
            var w = Mathf.Abs(Wave(t * .5f + Chance(i, 4))) * 4;
            g.Rect(x - w / 2, Mathf.Repeat(fall, 160) - 12, w, 3, inks[i % inks.Length]);
        }
    }

    public static void Speech(Canvas g, string text, float x, float y, float t, char ink = 'k', char paper = 'w',
                              int tail = 0)
    {
        if (t <= 0) return;
        var pop = Pop(0, .4f, t);
        var w = (g.Measure(text) + 10) * pop;
        var h = 18 * pop;
        g.Poly('k', At(x + tail * 6 - 4, y + h / 2 - 2), At(x + tail * 6 + 5, y + h / 2 - 2), At(x + tail * 12, y + h / 2 + 9));
        g.Box(x - w / 2, y - h / 2, w, h, paper);
        g.Poly(paper, At(x + tail * 6 - 2, y + h / 2 - 3), At(x + tail * 6 + 3, y + h / 2 - 3), At(x + tail * 11, y + h / 2 + 5));
        if (pop > .9f) g.Print(text, x, y - 6, ink, "");
    }
}

} // namespace Bloom
