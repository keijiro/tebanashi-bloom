using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using static Bloom.Motion;

namespace Bloom {

// Where a shot wants its caption. No rims means that the scene prints the
// words itself.
readonly struct Caption
{
    public readonly float X, Y;
    public readonly string Rims;
    public readonly char Ink, Flash;
    public readonly int Scale;

    public Caption(float x, float y, string rims = "k", char ink = 'w', char flash = 'y', int scale = 1)
      => (X, Y, Rims, Ink, Flash, Scale) = (x, y, rims, ink, flash, scale);
}

sealed class Lettering
{
    sealed class Page
    {
        public readonly List<(float beat, string text)> Words = new();
        public float Start, End = float.PositiveInfinity;
        public string Text = "";
    }

    readonly List<Page> _pages = new();

    // One line of the cue sheet is one caption. A bare time clears it.
    public Lettering(string lyrics)
    {
        foreach (var line in lyrics.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var words = line.Trim().Split(' ');
            var page = new Page { Start = Onset(words[0]) };
            for (var i = 0; i + 1 < words.Length; i += 2)
            {
                page.Words.Add((Onset(words[i]), words[i + 1]));
                page.Text += (i > 0 ? " " : "") + words[i + 1];
            }
            if (_pages.Count > 0) _pages[^1].End = page.Start;
            _pages.Add(page);
        }
        static float Onset(string word) => Score.Beat(float.Parse(word, CultureInfo.InvariantCulture));
    }

    Page Find(Caption style, float beat)
      => string.IsNullOrEmpty(style.Rims) ? null : _pages.Find(p => beat >= p.Start && beat < p.End && p.Words.Count > 0);

    public void Print(Canvas g, Caption style, float beat)
    {
        if (Find(style, beat) is not { } page) return;
        var x = style.X - g.Measure(page.Text, false, style.Scale) / 2;
        foreach (var (onset, text) in page.Words)
        {
            // Letters jump up one after another and land on the line.
            // Hide the ones to come instead of moving the ones in place.
            var t = beat - onset;
            Vector2 Jump(int i)
            {
                var u = t - .09f * i;
                return At(u < 0 ? float.NaN : 0, u < .5f ? -5 * Hop(u / .5f) : 0);
            }
            if (t >= 0)
                g.Print(text, x, style.Y, t < .4f ? style.Flash : style.Ink, style.Rims, false,
                        style.Scale, Jump, 0);
            x += g.Measure(text + " ", false, style.Scale);
        }
    }

    // The same line cast in blocks. Here the letters turn as they jump.
    public void Print(World w, Caption style, float beat)
    {
        if (Find(style, beat) is not { } page) return;
        var x = 0f;
        foreach (var c in page.Text) x -= Signs.Advance(w, c) / 2;
        foreach (var (onset, text) in page.Words)
        {
            var t = beat - onset;
            for (var i = 0; i < text.Length; i++)
            {
                var c = text[i];
                var u = t - .09f * i;
                x += Signs.Advance(w, c) / 2;
                if (u >= 0)
                {
                    var block = Signs.Type(w, c, t < .4f ? style.Flash : style.Ink, style.Rims);
                    var hop = u < .5f ? 5 * Hop(u / .5f) : 0;
                    w.Write(block, Place.To(style.X - Canvas.FrameWidth / 2 + x * style.Scale, Canvas.FrameHeight / 2 - style.Y - 12 * style.Scale + hop, 0)
                                        .Yaw(-90 * (1 - Out(0, .5f, u))).Size(style.Scale));
                }
                x += Signs.Advance(w, c) / 2;
            }
            x += 5;
        }
    }

    public static void Hook(Canvas g, float b, float x, float y, int scale = 2, string rims = "kw",
                            char hands = 'y', char bloom = 'p')
    {
        Vector2 Fall(int i)
        {
            var t = b - Score.Mora(i);
            if (t < 0) return At(float.NaN, 0);
            var drop = (1 - Pop(0, .45f, t)) * -16;
            var beat = b >= 3 ? 0 : -2 * Hop(b + i * .12f) * Ease(.5f, .8f, t);
            return At(0, drop + beat);
        }
        var left = x - g.Measure(Score.Title, true, scale) / 2;
        g.Print(Score.Title, left, y, hands, rims, true, scale, i => i < 4 ? Fall(i) : At(float.NaN, 0), 0);
        g.Print(Score.Title, left, y, bloom, rims, true, scale, i => i < 4 ? At(float.NaN, 0) : Fall(i), 0);
    }
}

} // namespace Bloom
