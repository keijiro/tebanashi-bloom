using UnityEngine;
using static Bloom.Motion;

namespace Bloom {

// Ways to get from one shot to the next. The first sheet holds the new shot,
// the second the old one, and t runs from zero to one.
static class Wipe
{
    public static void Slash(Canvas g, Canvas old, float t)
    {
        var edge = Ease(0, 1, t) * 330;
        g.Reveal(old, (x, y) => x + y * .6f > edge);
        g.Line(At(edge, 0), At(edge - 81, 135), 'w', 5);
    }

    public static void Blinds(Canvas g, Canvas old, float t)
      => g.Reveal(old, (x, y) => (x + y) % 40 / 40f > t * 1.5f - x / 480f);

    public static void Open(Canvas g, Canvas old, float t)
    {
        var r = Ease(0, 1, t) * 145;
        g.Reveal(old, (x, y) => (x - 120) * (x - 120) + (y - 68) * (y - 68) > r * r);
    }

    // A screen print: the dots swell until they touch.
    public static void Halftone(Canvas g, Canvas old, float t)
    {
        g.Reveal(old, (x, y) =>
        {
            var (u, v) = (x % 16 - 7.5f, y % 16 - 7.5f);
            var r = (t * 1.6f - (240 - x + y * .5f) / 510f) * 24;
            return r < 0 || u * u + v * v > r * r;
        });
    }

    public static void Star(Canvas g, Canvas old, float t)
    {
        var mask = g.Layer(7);
        var r = Ease(0, 1, t) * 330;
        mask.Star(120, 68, r + 5, r * .5f + 3, 5, t, 'w');
        mask.Star(120, 68, r, r * .5f, 5, t, 'k');
        g.Reveal(old, (x, y) => mask[x, y] == 0);
        for (var y = 0; y < g.Height; y++)
            for (var x = 0; x < g.Width; x++)
                if (mask[x, y] == 'w') g.Dot(x, y, 'w');
    }

    // Both shots move, like a filmstrip pulled along.
    public static void PushUp(Canvas g, Canvas old, float t) => Push(g, old, 0, 135 * (1 - Out(0, 1, t)));
    public static void PushLeft(Canvas g, Canvas old, float t) => Push(g, old, 240 * (1 - Out(0, 1, t)), 0);

    static void Push(Canvas g, Canvas old, float dx, float dy)
    {
        var layer = g.Layer(7);
        layer.Copy(g);
        g.Paste(old, dx > 0 ? dx - 240 : 0, dy > 0 ? dy - 135 : 0);
        g.Paste(layer, dx, dy);
    }
}

} // namespace Bloom
