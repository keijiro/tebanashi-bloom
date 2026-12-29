using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Bloom {

// Beats are counted from the first bar line. A bar has four of them.
static class Score
{
    public const float Length = 244.1f;

    // The slap of the bass that brings the wall down. From here on the film
    // is solid.
    public const float Solid = 399;

    const float LeadIn = .6f;
    const float Tempo = 128;

    public static float Beat(float time) => (time - LeadIn) * Tempo / 60;
    public static float Time(float beat) => beat * 60 / Tempo + LeadIn;

    // The hook is sung one letter to a mora.
    public const string Title = "手ばなしブルーム";
    public static float Mora(int i) => new[] { 0, .5f, .78f, 1.28f, 1.5f, 2, 2.5f, 2.78f }[i];
}

// Who is singing which vowel, taken from the score by Tools/voices.py.
sealed class Choir
{
    readonly Dictionary<char, (float[] times, char[] vowels)> _parts = new();

    public Choir(string cues)
    {
        foreach (var line in cues.Split('\n', StringSplitOptions.RemoveEmptyEntries))
        {
            var words = line.Split(' ');
            var times = new float[words.Length - 1];
            var vowels = new char[times.Length];
            for (var i = 0; i < times.Length; i++)
            {
                times[i] = float.Parse(words[i + 1][..^1], CultureInfo.InvariantCulture);
                vowels[i] = words[i + 1][^1];
            }
            _parts[line[0]] = (times, vowels);
        }
    }

    // The vowel on somebody's lips, or a dash at rest.
    public char this[char who, float time]
    {
        get
        {
            var (times, vowels) = _parts[who];
            var i = Array.BinarySearch(times, time);
            if (i < 0) i = ~i - 1;
            return i < 0 ? '-' : vowels[i];
        }
    }

    // Seconds since the last mora began.
    public float Since(char who, float time)
    {
        var (times, vowels) = _parts[who];
        var i = Array.BinarySearch(times, time);
        if (i < 0) i = ~i - 1;
        while (i >= 0 && vowels[i] == '-') i--;
        return i < 0 ? 99 : time - times[i];
    }
}

// Timing curves. Everything on screen is a function of the beat, so the film
// can be scrubbed, and an exported frame never depends on the one before.
static class Motion
{
    public static float Ramp(float a, float b, float t) => Mathf.InverseLerp(a, b, t);
    public static float Ease(float a, float b, float t) => Mathf.SmoothStep(0, 1, Ramp(a, b, t));

    // Arrives fast and settles.
    public static float Out(float a, float b, float t)
    {
        var x = 1 - Ramp(a, b, t);
        return 1 - x * x * x;
    }

    // Arrives fast, goes too far and comes back.
    public static float Pop(float a, float b, float t)
    {
        var x = Ramp(a, b, t) - 1;
        return 1 + x * x * (2.7f * x + 1.7f);
    }

    // A hop that takes off and lands at the ends of its unit of time.
    public static float Hop(float t)
    {
        t = Mathf.Repeat(t, 1);
        return 4 * t * (1 - t);
    }

    // One right after each onset, dying away over the given time.
    public static float Hit(float t, float decay, params float[] onsets)
    {
        var last = float.NegativeInfinity;
        foreach (var x in onsets) if (x <= t) last = x;
        return Mathf.Exp((last - t) / decay);
    }

    public static float Beat(float t, float decay = .3f) => Mathf.Exp(-Mathf.Repeat(t, 1) / decay);

    // How many of the onsets have passed.
    public static int Count(float t, params float[] onsets)
    {
        var n = 0;
        foreach (var x in onsets) if (x <= t) n++;
        return n;
    }

    public static float Wave(float t) => Mathf.Sin(t * 2 * Mathf.PI);

    // A repeatable random number for each index, between zero and one.
    public static float Chance(float index, int salt = 0)
    {
        var x = Mathf.Sin(index * 127.1f + salt * 311.7f) * 43758.547f;
        return x - Mathf.Floor(x);
    }

    public static Vector2 At(float x, float y) => new(x, y);
}

} // namespace Bloom
