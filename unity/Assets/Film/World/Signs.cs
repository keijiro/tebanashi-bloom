using UnityEngine;
using static Bloom.Motion;

namespace Bloom {

// Words that are not part of the lyrics
static class Signs
{
    // The title as a set of blocks, one for each mora
    public static Mesh Title(World w, int i)
      => w.Model("sign." + i, () => Sculptor.Letter(w.Art.Type(Score.Title[i], true), i < 4 ? 'y' : 'p', "kw", 4));

    // A line for the titles camera, centered on x with its top at y
    public static void Line(World w, string text, float x, float y, char ink, string rims, float t, int scale = 1)
    {
        var pen = 0f;
        foreach (var c in text) pen -= Advance(w, c) / 2;
        for (var i = 0; i < text.Length; i++)
        {
            var c = text[i];
            var age = t - i * .04f;
            pen += Advance(w, c) / 2;
            if (age > 0 && c != ' ')
                w.Write(Type(w, c, ink, rims), Place.To(x - Canvas.FrameWidth / 2 + pen * scale, Canvas.FrameHeight / 2 - y - 12 * scale + 4 * Hop(Mathf.Min(age * 2, .999f)), 0)
                                                    .Yaw(-90 * (1 - Out(0, .5f, age))).Size(scale));
            pen += Advance(w, c) / 2;
        }
    }

    public static float Advance(World w, char c) => c == ' ' ? 5 : w.Art.Type(c, false).Advance;

    public static Mesh Type(World w, char c, char ink, string rims)
      => w.Model("type." + c + ink + rims, () => Sculptor.Letter(w.Art.Type(c, false), ink, rims, 2));
}

} // namespace Bloom
