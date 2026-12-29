using UnityEngine;
using static Bloom.Motion;
using static Bloom.Props;

namespace Bloom {

static class Pre2
{
    // 落ちる？ まさか
    public static void Fall(Stage s, float b)
    {
        var g = s.Canvas;
        g.Ramp(0, 135, "nbvp");
        var caught = b - 4;
        // Nobody falls until they look down.
        var drop = Mathf.Max(0, b - 1.2f) * (1 - Out(4, 4.5f, b));
        for (var i = 0; i < 16; i++)
        {
            var y = Mathf.Repeat(Chance(i) * 200 - b * 6 - drop * 170, 200) - 30;
            if (i % 4 == 0) Cloud(g, Chance(i, 1) * 240, y, 9 + 8 * Chance(i, 2), 'P', 'V');
            else if (drop > .05f) g.Rect(Chance(i, 1) * 240, y, 1, 24, 'w');
        }

        var paddle = b < 1.2f;
        var x = 120f;
        var y1 = paddle ? 62 : caught < 0 ? 62 + 8 * Wave(b * 2) : 62 + 14 * Hit(caught, .3f, 0) * Mathf.Cos(caught * 9);
        if (caught < .02f)
            new Witch
            {
                Eyes = paddle ? "open" : b < 2 ? "wide" : "tight", Mouth = paddle ? "smile" : "o", Look = At(0, paddle ? 0 : 3), Hat = drop * 5,
                Left = paddle ? At(-14, 4) : At(-15 + Wave(b * 4), -14), Right = paddle ? At(14, 4) : At(15 - Wave(b * 4), -14),
                LeftFoot = At(-4 + (paddle ? 7 * Wave(b * 3) : -3), 19), RightFoot = At(4 + (paddle ? -7 * Wave(b * 3) : 3), 19)
            }.Draw(s, x, y1);
        else
            new Witch
            {
                Riding = true, Eyes = "wink", Mouth = "grin", Sag = 7 * Hit(caught, .25f, 0) * Mathf.Cos(caught * 9), Wag = 3 * Wave(b * 2),
                Left = At(-15, -12 + 3 * Wave(b)), Right = At(15, -12 - 3 * Wave(b)), Hat = 7 * Hit(caught, .2f, 0)
            }.Draw(s, x, y1);

        var come = Ramp(3, 4, b);
        if (come > 0 && caught < 0) Broom(g, Mathf.Lerp(-80, x - 19, come * come), y1 + 10 + 30 * (1 - come), -.3f * (1 - come));

        // Friends on both sides say it after her.
        for (var i = 0; i < 2; i++)
        {
            var t = b - (caught > 0 ? 6 : 2) - i * .1f;
            var show = Pop(0, .4f, t) * (caught > 0 ? 1 : 1 - Ease(3.4f, 3.8f, b));
            if (t <= 0) continue;
            var side = i * 2 - 1;
            new Witch
            {
                Who = "bc"[i], Riding = true, Eyes = caught > 0 ? "happy" : "wide", Mouth = "grin", Look = At(-side * 2, 0),
                Left = At(-13, caught > 0 ? -12 : 8), Right = At(13, caught > 0 ? -12 : 8), Wag = 2 * Wave(b)
            }.Draw(s, 120 + side * (170 - 90 * show), 74 + 3 * Wave(b * .5f));
        }
        Props.Burst(g, x, y1 + 8, caught * 1.6f, 60, 'w', 14, 2);
    }

    public static void Count(Stage s, float b) => Pre1.Countdown(s, b, "vopn", "obrw");

    // ぱっ, and all of them this time
    public static void Release(Stage s, float b)
    {
        var g = s.Canvas;
        var step = Motion.Count(b, 3, 3.28f, 3.5f, 3.78f);
        g.Fill("noyop"[step]);
        if (step > 0) g.Rays(120, 76, step * .2f, 9, "noyop"[step], "oyYyP"[step]);
        else Stars(g, 0, 80);

        // The slap brings them in one after another.
        for (var i = 0; i < 4; i++)
        {
            if (step > 0 && i >= step) continue;
            if (step == 0 && i != 1) continue;
            var x = step == 0 ? 120 : 33 + i * 58;
            var w = new Witch
            {
                Who = "badc"[i], Voice = 'a', Riding = true, Eyes = step == 0 ? "wide" : "happy", Mouth = "a", Hat = step == 0 ? 6 : 2,
                Left = At(-18, -11), Right = At(18, -11), LeftFoot = At(-10, 17), RightFoot = At(10, 17)
            };
            w.Draw(s, x, step == 0 ? 66 : 84 + i % 2 * 5);
        }
        if (step == 0)
        {
            Props.Burst(g, 120, 62, Mathf.Min(b * 2, .6f), 120, 'y', 20, 3);
            g.Print("ぱ", 46, 40, 'y', "kw", true, 4);
            g.Print("っ", 196, 40, 'y', "kw", true, 4);
        }
        if (b < .12f) g.Fill('w');
    }
}

} // namespace Bloom
