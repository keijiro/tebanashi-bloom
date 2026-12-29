using UnityEngine;
using static Bloom.Motion;

namespace Bloom {

// A great witch. Mostly hat, robe and disappointment.
sealed class Elder
{
    public char Who = 'a';
    public string Eyes = "sad", Mouth = "sad";
    public Vector2 Look;
    public float Slump;             // zero sits upright, one is a puddle
    public Vector2 Left = At(-15, 24), Right = At(15, 24);
    public float Hat;

    // The seat is at y.
    public void Draw(Canvas g, float x, float y)
    {
        var dye = g.Dress("elder." + Who);
        var chin = y - 26 + 10 * Slump;
        var wide = Who == 'b' ? 5 : 0;

        for (var i = -1; i <= 1; i += 2)
        {
            g.Oval(x + i * 10, y + 6, 6, 4, 'k');
            g.Hose(At(x + i * 12, y + 6), At(x + i * 16, y + 7), At(x + i * 18, y + 3), 1, 'c');
        }
        Bell(g, x, chin + 4, y + 3, 15 + wide, 21 + wide + 5 * Slump, (char)dye[(byte)'6'], (char)dye[(byte)'7']);
        for (var i = 0; i < 3; i++) g.Ball(x, chin + 9 + i * 6, 1, 'y');

        Head(g, x, chin);
        Arm(g, At(x - 13 - wide, chin + 7), At(x, chin) + Left, dye);
        Arm(g, At(x + 13 + wide, chin + 7), At(x, chin) + Right, dye);
    }

    public void Head(Canvas g, float x, float y)
    {
        var dye = g.Dress("elder." + Who);
        g.Cel("elder.face", x, y, dye);
        g.Cel("elder.eyes." + Eyes, x + Look.x, y + Look.y, dye);
        if (Who == 'b') g.Cel("elder.glasses", x + Look.x, y + Look.y);
        g.Cel("elder.mouth." + Mouth, x + Look.x, y + Look.y, dye);
        g.Cel("elder." + Who + ".hair", x, y, dye);
        g.Cel("elder." + Who + ".nose", x + Look.x * 1.5f, y + Look.y * 1.5f, dye);
        g.Cel("elder.hat", x, y - Hat, dye);
    }

    static void Arm(Canvas g, Vector2 shoulder, Vector2 hand, Costume dye)
    {
        var elbow = At(shoulder.x + (shoulder.x < hand.x ? -4 : 4), (shoulder.y + hand.y) / 2 + 3);
        g.Hose(shoulder, elbow, hand, 2, (char)dye[(byte)'6']);
        Witch.Hand(g, hand);
    }

    // A robe: narrow shoulders, wide hem.
    public static void Bell(Canvas g, float x, float top, float bottom, float r0, float r1, char ink, char shade)
    {
        for (var pass = 1; pass >= 0; pass--)
            for (var y = Canvas.Snap(top) - pass; y <= Canvas.Snap(bottom) + pass; y++)
            {
                var t = Mathf.Clamp01((y - top) / (bottom - top));
                var r = Mathf.Lerp(r0, r1, t * t * (3 - 2 * t));
                if (t < .12f) r -= (1 - t / .12f) * 5;
                if (t > .9f) r -= (t - .9f) * 30;
                g.Rect(x - r - pass, y, r * 2 + pass * 2 + 1, 1, pass == 1 ? 'k' : t > .82f ? shade : ink);
            }
    }
}

} // namespace Bloom
