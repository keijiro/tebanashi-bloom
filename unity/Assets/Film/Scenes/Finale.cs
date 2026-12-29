using UnityEngine;
using static Bloom.Motion;
using static Bloom.Place;

namespace Bloom {

// The last chorus. It starts one beat early, on the slap of the bass.
static class Finale
{
    static float[] Knocks => new[] { 0, .28f, .5f, .78f };

    static Vector3 Sheet => V(0, 40, 0);

    static float Seconds(float beats) => beats * 60 / 128;

    // From a place on the 2D sheet to the world
    static Vector3 OnSheet(float x, float y) => Sheet + V((x - Canvas.FrameWidth * .5f) * World.Dot, (Canvas.FrameHeight * .5f - y) * World.Dot, 0);

    // The only time in the film that something is allowed to come at you.
    public static void Break(Stage s, float b)
    {
        var w = s.World;
        var t = b - 1;

        // Four hits from behind, each with more of a will
        var push = 0f;
        var turn = 0f;
        for (var i = 0; i < 4; i++)
        {
            push += (.35f + .22f * i) * Pop(Knocks[i], Knocks[i] + .2f, b);
            turn += Out(Knocks[i], Knocks[i] + .25f, b) / 4;
        }
        var jolt = t < 0 ? Hit(b, .09f, Knocks) * Ramp(-.01f, 0, b) : Mathf.Exp(-t * 2.4f);

        // The camera backs off from the blast, then follows the light.
        var front = 62 * Mathf.Pow(Ease(.15f, 4.4f, t), 1.2f);
        var chase = Ease(.35f, 1.5f, t);
        var back = World.Reach + 1.5f * turn + 5 * Out(0, .3f, t);
        var orbit = Quaternion.Euler(7 * turn * (1 - Ease(0, .5f, t)), 21 * turn * (1 - Ease(0, .5f, t)), 0);
        var eye = Vector3.Lerp(Sheet + orbit * V(0, 0, -back), V(0, 45.5f, front - 17), chase);
        var target = Vector3.Lerp(Sheet, V(0, 32.5f, front + 40), chase);
        eye += V(Wave(b * 9.7f), Wave(b * 8.3f + .3f), 0) * .35f * jolt;
        w.Look(eye, target, Mathf.Lerp(World.Fov, 54, Ease(.3f, 1.4f, t)), 2.5f * jolt * Wave(b * 7));
        w.Sky(center: V(0, .1f, 1), haze: .0018f);
        w.Waves(360 * Ease(.15f, 3.6f, t), 0);
        w.Glow(1.4f * Ramp(0, 1, b) + 2 * Mathf.Exp(-Mathf.Max(0, t) * 2) - (t > 0 ? 1.1f : 0));

        // Slow motion between the bang and the rush
        var burst = t < 0 ? 0 : .34f * Out(0, .5f, t) + Seconds(t) * Mathf.Lerp(.25f, 1, Ease(.5f, 1.5f, t));
        var sheet = s.Canvas.Layer(3);
        Bridge.Backdrop(sheet, 15);
        w.Wall(sheet, Sheet, push * .8f, burst, Ramp(0, .08f, b));

        for (var i = 0; i < 4; i++)
        {
            if (t < 0) Cutout(s, i, push, b);
            else Diver(s, i, t, front);
        }

        // Up in the light, each letter comes down on a cloud of its own.
        for (var i = 0; i < 8; i++)
        {
            var age = t - Score.Mora(i);
            var clap = t >= 3 ? Hit(t, .16f, 3, 3.5f) : 0;
            var thud = age > .25f ? Mathf.Exp(-(age - .25f) * 5) * Mathf.Cos((age - .25f) * 14) : 0;
            var x = (i - 3.5f) * 14.6f;
            var y = 33.5f + 1.2f * Wave(t * .25f + i * .17f) - 1.6f * thud;
            w.Put(w.Model("cloud." + i % 6, () => Sculptor.Cloud(i % 6)), To(x, y - 5.5f, 141).Size(.5f, .5f - .12f * thud, .5f));
            if (age < 0) continue;
            var fall = 44 * (1 - Ramp(0, .25f, age) * Ramp(0, .25f, age));
            w.Put(Signs.Title(w, i), To(x, y + fall + 3 * clap, 139).Yaw((i - 3.5f) * 3).Roll(8 * clap * (i % 2 * 2 - 1)).Size(1.16f, 1.16f * (1 - .16f * thud), 1.16f));
        }

        if (t is >= 0 and < .3f) s.Canvas.Veil('w', 1 - t / .3f);
    }

    // Until the break the four are part of the drawing, if a rather thick one.
    static void Cutout(Stage s, int i, float push, float b)
    {
        var w = s.World;
        const int Wide = 96, High = 80;
        var left = 33 + i * 58 - Wide / 2;
        var mesh = w.Model("cutout." + i, () =>
        {
            var (time, front) = (s.Time, s.Canvas);
            s.Cue(Score.Time(Score.Solid));
            s.Canvas = front.Layer(4);
            Bridge.Pointer(s, i, 15);
            var plate = Sculptor.Plate(s.Canvas, left, 55, Wide, High, 3);
            s.Canvas = front;
            s.Cue(time);
            return plate;
        });
        // Flush with the paper at first, then riding on the bulge
        var bulge = push * 1.2f * Mathf.Exp(-(OnSheet(33 + i * 58, 70) - OnSheet(118, 45)).sqrMagnitude * .03f);
        var hop = Hit(b, .1f, Knocks) * .25f * Ramp(0, .05f, b);
        w.Put(mesh, To(OnSheet(left + Wide / 2, 55 + High / 2)).Move(0, hop, .148f - .3f * Ramp(0, .1f, b) - bulge - hop).Size(World.Dot, World.Dot, World.Dot * 1.2f));
    }

    // And then they are not a drawing any more.
    static void Diver(Stage s, int i, float t, float front)
    {
        var from = OnSheet(33 + i * 58, 98);
        var to = V(new[] { -6.5f, 0, 6.8f, 13 }[i] - 3, 37.6f + new[] { 1.2f, 0, 1.6f, -.4f }[i], new[] { -1, 3, .5f, 2.5f }[i]);
        var go = Ease(.2f, 1.6f, t);
        var p = Vector3.Lerp(from, to, go) + V(0, .5f * Wave(t * .5f + i * .21f) * go, front);
        // Blown up like a balloon, back to front
        var depth = Mathf.Lerp(.06f, 1, Pop(.02f, .55f, t));
        // Hands off, all around, on the word
        var spin = 360 * Ease(1.4f + i * .25f, 2.5f + i * .25f, t);
        var up = Pop(0, .4f, t);
        var wave = 3 * Wave(t + i * .25f);
        var clap = t >= 3 ? Hit(t, .2f, 3, 3.5f) : 0;
        var hands = Vector3.Lerp(V(16, 6, 0), V(5, 25, -3), clap);
        new Doll
        {
            Who = "badc"[i], Riding = true, Course = Mathf.Lerp(180, 90, go) - spin, Eyes = "happy", Mouth = "grin", Hat = 5 * Mathf.Exp(-t * 3) * up, Swing = 3 * go,
            Left = Vector3.Lerp(V(-12, -8, -3), V(-hands.x, hands.y + wave, hands.z), up), Right = Vector3.Lerp(V(12, -8, -3), V(hands.x, hands.y - wave, hands.z), up)
        }.Put(s, To(p).Pitch(12 * go).Yaw(180 + spin).Size(World.Dot, World.Dot, World.Dot * depth));
    }

    // The hole they came through stays where it was.
    static void Remains(Stage s)
    {
        var sheet = s.Canvas.Layer(3);
        Bridge.Backdrop(sheet, 15);
        s.World.Wall(sheet, Sheet, 0, 9, 1);
    }

    // On a broom that heads for +z, whichever way she looks herself
    static Doll Rider(char who, float yaw = 180) => new()
    {
        Who = who, Riding = true, Course = -90 - yaw, Eyes = "happy", Mouth = "grin", Swing = 3
    };

    // 両手が 空いた. A turn around the heroine, because now there is a behind.
    public static void Hands(Stage s, float b)
    {
        var w = s.World;
        var focus = V(0, 38, 62 + 15 * b);
        var around = Mathf.Lerp(-24, 66, Ease(0, 4.2f, b));
        w.Look(focus + Quaternion.Euler(-15, around, 0) * V(0, 1.2f, 12.5f), focus + V(0, -.5f, 0), 46, 3 * Wave(b * .25f));
        w.Sky(center: V(-.25f, .2f, -1));
        w.Focus(12.5f, 5);
        w.Light(V(.35f, .75f, .8f));
        Remains(s);
        for (var i = 0; i < 4; i++)
        {
            var free = Pop(0, .5f, b - (i == 0 ? 0 : 1.5f));
            var p = focus + V(new[] { 0, -6.3f, 6.4f, 1.5f }[i], new[] { 0, 1, .6f, 3.6f }[i] + .4f * Wave(b * .5f + i * .3f), new[] { 0, -4.5f, -6, -11 }[i]);
            var wiggle = Wave(b * 2 + i * .3f);
            var witch = Rider("abcd"[i]);
            witch.Eyes = i == 0 && b % 2 < 1 ? "open" : "happy";
            witch.Nod = V(0, 0, 7 * Wave(b * .5f + i * .2f));
            witch.Left = Vector3.Lerp(V(-10, -9, -5), V(-18, 9 + 3 * wiggle, -4), free);
            witch.Right = Vector3.Lerp(V(10, -9, -5), V(18, 9 - 3 * wiggle, -4), free);
            witch.Put(s, To(p).Yaw(180).Pitch(-8).Roll(6 * Wave(b * .25f + i * .4f)).Size(World.Dot));
        }
        for (var i = 0; i < 6; i++) Toys.Spark(w, focus + V(3 * Mathf.Cos(i * 2.4f), 1.6f * Mathf.Sin(i * 2.4f) + 1, .8f), (b - 1.5f - i * .09f) / .8f, .8f, "yw"[i % 2]);
    }

    // 月ごと 抱っこ. No need to choose between the crescent and the rest.
    public static void Moon(Stage s, float b)
    {
        var w = s.World;
        var center = V(20, 62, 60);
        var turn = Mathf.Lerp(22, -26, Ease(-1, 4.5f, b));
        var squeeze = Pop(1.78f, 2.2f, b);
        w.Look(center + Quaternion.Euler(3, turn, 0) * V(0, .8f, -22), center + V(0, -1.3f, 0), 46);
        w.Sky("vpY", center: V(0, .12f, 1));
        var beat = 1 + .02f * Beat(b);
        var moon = w.Model(squeeze > .3f ? "moon.awake" : "moon.asleep", () => Sculptor.Ball(27, 'Y', w.Art[squeeze > .3f ? "moon.awake" : "moon.face"], 'y'));
        w.Put(moon, To(center).Roll(4 * Wave(b * .25f)).Size(.165f * beat * (1 - .05f * squeeze), .165f * beat, .165f * beat));

        var arms = V(19 + 2 * squeeze, 2, -13);
        for (var i = 0; i < 4; i++)
        {
            var come = 7 * (1 - Out(-.6f + .2f * i, .8f + .2f * i, b));
            var kick = 5 * Wave(b + i * .25f);
            var witch = new Doll { Who = "abcd"[i], Eyes = "happy", Left = V(-arms.x, arms.y, arms.z), Right = arms, LeftFoot = V(-6, -19, 3 + kick), RightFoot = V(6, -19, 3 - kick) };
            Matrix4x4 place;
            if (i < 2)
            {
                // Cheek to cheek from the sides
                var side = i == 0 ? 1 : -1;
                witch.Nod = V(0, -66 * side, 6 * Wave(b * .5f));
                place = To(center).Yaw(-88 * side).Move(0, -.6f, -5.3f + .15f * squeeze - come).Yaw(180);
            }
            else if (i == 2)
            {
                // Flat on top, chin on the edge
                witch.Nod = V(74, 0, 6 * Wave(b * .5f));
                witch.LeftFoot = V(-5, -19, 7 + kick);
                witch.RightFoot = V(5, -19, 7 - kick);
                place = To(center + V(0, 5.1f - .15f * squeeze + come, -1.5f)).Turn(Quaternion.LookRotation(Vector3.up, V(0, .25f, -1)));
            }
            else
            {
                // And one to carry it all
                witch.Mouth = "cat";
                witch.Riding = true;
                (witch.Left, witch.Right, witch.LeftFoot, witch.RightFoot) = (V(-17, 15, -3), V(17, 15, -3), null, null);
                place = To(center + V(0, -6.35f + .2f * squeeze - come, -1.6f));
            }
            witch.Put(s, place.Size(World.Dot));
        }
        for (var i = 0; i < 9; i++)
        {
            var a = i * 40 + b * 12;
            var p = center + Quaternion.Euler(0, 0, a) * V(10 + 2.4f * (i % 3), 0, 3);
            Toys.Spark(w, p, Mathf.Repeat(b * .5f + i * .37f, 1), 1.3f, "wY"[i % 2]);
        }
    }

    // きみとも つなぐ. The ring from below. One hand is for you.
    public static void Ring(Stage s, float b)
    {
        var w = s.World;
        var center = V(0, 60, 60);
        var reach = Pop(1.5f, 2.1f, b);
        w.Look(center + V(.6f, -13.5f + 1.2f * Out(0, 4, b), -1.5f), center, 46);
        w.Sky("bsS", center: V(.02f, 1, .03f));
        // Lit from below, where the land would be in the way of any shadow
        w.Light(V(-.4f, -.7f, -.6f), false);
        var lens = w.Lens;
        for (var i = 0; i < 4; i++)
        {
            var angle = i * 90 + 170 + 26 * b;
            var outward = Quaternion.Euler(0, angle, 0) * Vector3.forward;
            var facing = Quaternion.LookRotation(Vector3.up, -outward);
            var kick = 3 * Wave(b * 2 + i * .25f);
            var grip = V(27, 9, -2);
            var witch = new Doll
            {
                Who = "abcd"[i], Eyes = i == 0 && reach > .5f ? "open" : "happy", Mouth = "grin", Left = V(-grip.x, grip.y, grip.z), Right = grip,
                LeftFoot = V(-6, -21, 3 + kick), RightFoot = V(6, -21, 3 - kick), Nod = V(-8, 0, 0)
            };
            var place = To(center + outward * 3.7f).Turn(facing).Size(World.Dot);
            witch.Reaching = i == 0 && reach > .02f;
            if (i == 0) witch.Right = Vector3.Lerp(grip, place.inverse.MultiplyPoint3x4(lens.MultiplyPoint3x4(V(-.35f, -.5f, 3.6f))), reach);
            // Whoever is let go of waves.
            if (i == 3) witch.Left = Vector3.Lerp(V(-grip.x, grip.y, grip.z), V(-20, 14 + 4 * Wave(b * 2), -6), reach);
            witch.Put(s, place);
            if (witch.Reaching)
            {
                var palm = w.Model("palm", Sculptor.Palm);
                w.Put(palm, To(place.MultiplyPoint3x4(witch.Right)).Turn(lens.rotation).Roll(-12 + 9 * Wave(b)).Size(World.Dot * .66f * reach));
            }
        }
        Toys.Confetti(w, b, 60, "pyws", 30, .3f, -1.4f);
    }

    // The whole town jumps for the title.
    public static void Street(Stage s, float b)
    {
        var w = s.World;
        var clap = b >= 3 ? Hit(b, .18f, 3, 3.5f) : 0;
        var z = 26 + 18 * Out(0, 5, b);
        w.Look(V(3.4f * Wave(b * .125f), 26, z), V(0, 22.5f, z + 40), 58, 2 * Wave(b * .25f));
        w.Waves(999, 0, hop: .16f * Beat(b, .22f) + .22f * clap);
        w.Sky("bsS", center: V(0, .28f, 1));

        // An arch over the square
        Toys.Title(w, b, i =>
        {
            var a = Mathf.Lerp(166, 14, i / 7f) * Mathf.Deg2Rad;
            var hop = 2 * Hop(b + i * .12f) * Ramp(3, 2.8f, b) + 4 * clap;
            return To(Land.Square + V(Mathf.Cos(a) * 33, 14 + Mathf.Sin(a) * 16 + hop, -2)).Roll((a * Mathf.Rad2Deg - 90) * .4f).Size(.86f);
        });
        for (var i = 0; i < 4; i++)
        {
            var p = V((i - 1.5f) * 5.6f, 21.6f + 1.1f * Wave(b * .5f + i * .25f), z + 15 + (i % 2) * 2);
            var spin = 360 * Ease(.4f * i, 1 + .4f * i, b);
            var witch = Rider("cabd"[i], 180 + spin);
            var hands = b >= 3 ? V(4, 24, -4) : V(15, 12 + 5 * Wave(b + i * .25f), -2);
            witch.Left = V(-hands.x, hands.y, hands.z);
            witch.Right = hands;
            witch.Hat = 6 * clap;
            witch.Put(s, To(p + V(0, 1.6f * clap, 0)).Yaw(180 + spin).Roll(8 * Wave(b * .5f + i * .25f)).Size(World.Dot));
        }
    }

    // どこでも 行ける. Down the rainbow, for example.
    public static void Rainbow(Stage s, float b)
    {
        var w = s.World;
        var frame = To(-64, -6, 214).Yaw(-14);
        Vector3 Slide(float t)
        {
            var a = Mathf.Lerp(112, 30, t / 5) * Mathf.Deg2Rad;
            return frame.MultiplyPoint3x4(V(Mathf.Cos(a), Mathf.Sin(a), 0) * 75.6f * 1.15f);
        }
        var lead = Slide(b);
        w.Look(lead + V(7 + b, 5.5f, -17), lead + V(-2.5f, .6f, 0), 50, -9 + 4 * b);
        w.Sky("bsS", center: V(-.3f, .1f, 1));
        for (var i = 0; i < 4; i++)
        {
            var (p, q) = (Slide(b - i * .42f), Slide(b - i * .42f + .05f));
            var along = Mathf.Atan2(q.y - p.y, q.x - p.x) * Mathf.Rad2Deg;
            var hop = b >= 3 ? 1.6f * Hop((b - 3) * 2 - i * .2f) * Ramp(4, 3.9f, b) : 0;
            var wiggle = 4 * Wave(b * 2 + i * .3f);
            new Doll
            {
                Who = "abcd"[i], Riding = true, Eyes = i == 0 ? "star" : "happy", Mouth = "grin", Swing = -2, Hat = 4 + 2 * Wave(b * 2 + i * .2f),
                Left = V(-17, 12 + wiggle, -3), Right = V(17, 12 - wiggle, -3)
            }.Put(s, To(p).Yaw(-14).Roll(along).Move(0, 2.1f + hop, 0).Size(World.Dot));
            for (var j = 0; j < 5; j++) Toys.Spark(w, Slide(b - i * .42f - .1f - j * .09f) + V(0, .4f + .9f * Chance(i, j), -1.4f), Mathf.Repeat(b * 2 + Chance(i, j + 5), 1), .9f, "yws"[j % 3]);
        }
    }

    // The map is flat. It shows where the drawings used to end.
    static void Chart(Canvas g, float b)
    {
        g.Fill('C');
        g.Box(3, 3, 234, 129, 'W', 'c');
        g.Rect(8, 8, 224, 119, 's');
        for (var i = 0; i < 40; i++) g.Rect(12 + i * 53 % 214, 12 + i * 29 % 108, 6, 1, 'S');
        g.Oval(112, 70, 84, 46, 'Y');
        g.Oval(112, 68, 80, 43, 'G');
        g.Oval(74, 62, 26, 15, 'g');
        g.Oval(160, 84, 20, 12, 'm');
        for (var i = 0; i < 7; i++)
        {
            var (x, y) = (96 + i % 4 * 17, 48 + i / 4 * 20);
            g.Rect(x, y, 10, 8, 'w');
            g.Poly("rvpob"[i % 5], At(x - 2, y), At(x + 5, y - 7), At(x + 12, y));
        }
        // The one and only route
        for (var i = 0; i < 26; i++)
        {
            var t = i / 25f;
            if (t < b * .3f) g.Rect(40 + 146 * t, 96 - 44 * Mathf.Sin(t * 2.6f) + 10 * Mathf.Sin(t * 9), 4, 3, 'r');
        }
        g.Line(At(182, 58), At(194, 70), 'r', 3);
        g.Line(At(194, 58), At(182, 70), 'r', 3);
        g.Disc(212, 28, 13, 'W');
        g.Poly('r', At(212, 14), At(208, 28), At(216, 28));
        g.Poly('n', At(212, 42), At(208, 28), At(216, 28));
    }

    // 地図なら そんなの いらない. The real thing is right behind the paper.
    public static void Map(Stage s, float b)
    {
        var w = s.World;
        var here = V(-8, 34, 40 + 3 * b);
        var turn = Ease(3.2f, 5.4f, b);
        var let = b - 4.78f;
        var eye = here + Quaternion.Euler(Mathf.Lerp(13, 6, turn), Mathf.Lerp(17, 150, turn), 0) * V(0, Mathf.Lerp(2, 1.3f, turn), -Mathf.Lerp(9.5f, 11.5f, turn));
        w.Look(eye, here + V(1.6f * (1 - turn), .6f, 0) + Quaternion.Euler(0, Mathf.Lerp(0, 150, turn), 0) * V(0, 0, 3 * (1 - turn)), 50);
        w.Sky(center: V(.1f, .25f, turn < .5f ? 1 : -1));
        w.Focus(Mathf.Lerp(10, 11, turn), 8);
        w.Light(V(.8f, .8f, .1f));

        var chart = s.Canvas.Layer(4);
        Chart(chart, b);
        // Held up, lowered, let go
        var hold = To(here + V(3, 1.9f + .1f * Wave(b * .5f), 2.6f)).Pitch(Mathf.Lerp(6, 62, Ease(2.6f, 3.6f, b)));
        var fly = Mathf.Max(0, let);
        var place = let < 0 ? hold.Move(0, -1.2f * Ease(2.6f, 3.6f, b), 0)
                  : To(here + V(3 - 1.7f * fly * fly, .7f + 5.2f * fly - .35f * fly * fly, 2.6f + 2.2f * fly)).Pitch(62 + 190 * fly).Yaw(90 * fly).Roll(60 * Wave(fly * .5f));
        var air = .1f + .5f * Mathf.Min(1, fly * 2);
        w.Paper(chart, place, uv => V((uv.x - .5f) * 7.6f, (uv.y - .5f) * 4.3f, air * Mathf.Sin(uv.x * 7 - b * 6) * (.4f + .6f * uv.y)));

        var up = Pop(0, .5f, let);
        var witch = new Doll { Who = 'a', Riding = true, Course = 90, Eyes = b < 3.5f ? "open" : let < 0 ? "shut" : "happy", Mouth = let < 0 ? "flat" : "grin" };
        // そんなの: she shakes her head.
        witch.Nod = V(6, b is > 3.5f and < 4.8f ? 16 * Wave((b - 3.5f) * 1.5f) : 0, 0);
        var grab = V(24, Mathf.Lerp(-1, -16, Ease(2.6f, 3.6f, b)), Mathf.Lerp(-23, -20, Ease(2.6f, 3.6f, b)));
        var free = V(16, 16 + 4 * Wave(b * 2), -3);
        // She has her back to the audience, so the paper is on her left.
        witch.Left = Vector3.Lerp(V(-grab.x - 16, grab.y + 7, grab.z), V(-free.x, free.y, free.z), up);
        witch.Right = Vector3.Lerp(V(grab.x - 13, grab.y + 3, grab.z), free, up);
        witch.Hat = 5 * up * Mathf.Exp(-Mathf.Max(0, let) * 2);
        witch.Put(s, To(here).Yaw(180).Size(World.Dot));

        // The last one waits out of sight, clear of the way the camera goes around.
        for (var i = 0; i < 3; i++)
        {
            var pal = Rider("bcd"[i]);
            pal.Eyes = b < 4.78f ? "open" : "happy";
            pal.Nod = V(0, b < 4.78f ? new[] { 40, -40, 34 }[i] : 0, 0);
            var wave = 5 * Wave(b * 2 + i * .3f) * up;
            pal.Left = Vector3.Lerp(V(-8, -7, -6), V(-16, 13 + wave, -3), up);
            pal.Right = Vector3.Lerp(V(8, -7, -6), V(16, 13 - wave, -3), up);
            pal.Put(s, To(here + V(new[] { -4.6f, 8.8f, 8 }[i], new[] { -.6f, 1.4f, -.6f }[i] + .3f * Wave(b * .5f + i * .3f), new[] { 1.8f, 2.4f, -4.5f }[i])).Yaw(180).Size(World.Dot));
        }
    }

    // The third time around it is written across the sky.
    public static void Skywriting(Stage s, float b)
    {
        var w = s.World;
        var clap = b >= 3 ? Hit(b, .18f, 3, 3.5f) : 0;
        w.Look(V(0, 46 + b * .7f, 40 - 1.5f * b), V(0, 49, 100), 50, -3 + 1.5f * b);
        w.Sky("vbs", center: V(0, -.05f, 1));
        w.Light(V(-.3f, .6f, -.8f));
        float Along(float t) => Mathf.Lerp(-3.9f, 4.4f, Mathf.InverseLerp(-.1f, 3.05f, t)) * 9.4f;
        for (var k = 0; k < 4; k++)
        {
            Vector3 Path(float t) => V(Along(t) - k * 2.6f + Mathf.Max(0, t - 3.05f) * 24, 47 + 5.2f * Mathf.Sin(t * 2.4f - k * .5f) + (k - 1.5f) * 3.1f, 84 - 3 * Mathf.Cos(t * 2.4f - k * .5f));
            var (p, q) = (Path(b), Path(b + .03f));
            Toys.Ribbon(w, Path, b - .12f, 1.5f, "pysG"[k], 1.1f, 40);
            var climb = Mathf.Atan2(q.y - p.y, q.x - p.x) * Mathf.Rad2Deg;
            new Doll
            {
                Who = "abcd"[k], Riding = true, Eyes = "happy", Mouth = "grin", Left = V(-16, 13 + 3 * Wave(b * 2 + k * .2f), -3), Right = V(16, 13 - 3 * Wave(b * 2 + k * .2f), -3)
            }.Put(s, To(p).Roll(climb * .7f).Size(World.Dot * 1.5f));
        }
        Toys.Title(w, b, i => To((i - 3.5f) * 9.4f, 44 + 2.2f * Mathf.Sin(i * .8f - b * 1.5f) + 3 * clap, 92).Yaw(18 * Mathf.Exp(-3 * (b - Score.Mora(i)))).Roll(9 * clap * (i % 2 * 2 - 1)).Size(.76f));
        Toys.Confetti(w, b, 70, "pywsG", 40, .4f);
    }

    // 風まで 笑う
    public static void Wind(Stage s, float b)
    {
        var w = s.World;
        var center = V(-30, 44, 80);
        w.Look(center + Quaternion.Euler(6, -20 + 14 * b, 0) * V(0, .5f, -21), center + V(0, .3f, 0), 46);
        w.Sky("tmM", center: V(0, .2f, 1));
        for (var i = 0; i < 6; i++)
        {
            var a = i * 60 + b * 44;
            // Whoever comes between the camera and the four ducks.
            var duck = 3.4f * Mathf.Clamp01(Mathf.Cos((a - 14 * b + 20) * Mathf.Deg2Rad) * 1.6f);
            var ha = b > 1.5f ? Hop(b * 2 + i * .1f) : .3f * Hop(b);
            var p = center + Quaternion.Euler(0, a, 0) * V(0, 1.4f * Wave(b * .25f + i * .33f) + (i % 2) * 3.2f - 1.4f - duck, -9.5f);
            var gust = w.Model("gust", () => Sculptor.Turn(w.Art["gust"], .7f, 2.4f, 'w'));
            w.Put(gust, To(p).Yaw(-20 + 14 * b + 34 * Wave(b * .25f + i * .29f)).Roll(10 * Wave(b + i * .2f)).Size(World.Dot * 1.6f * (1 + .10f * ha), World.Dot * 1.6f * (1 - .12f * ha), World.Dot * 1.6f));
            Toys.Ribbon(w, t => center + Quaternion.Euler(0, i * 60 + t * 44, 0) * V(0, 1.4f * Wave(t * .25f + i * .33f) + (i % 2) * 3.2f - 1.4f + .5f * Mathf.Sin(t * 9 + i), -9.5f), b - .32f, 1.1f, 'w', .34f, 26);
        }
        for (var i = 0; i < 4; i++)
        {
            var spin = b * 70 + i * 90;
            new Doll
            {
                Who = "abcd"[i], Riding = true, Eyes = i == 1 ? "tight" : "happy", Mouth = "a", Left = V(-15, 9 + 5 * Wave(b * 2 + i * .3f), -3), Right = V(15, 9 - 5 * Wave(b * 2 + i * .3f), -3),
                Hat = 3 + 3 * Hop(b * 2 + i * .3f)
            }.Put(s, To(center + Quaternion.Euler(0, spin, 0) * V(0, .7f * Wave(b * .5f + i * .25f), -3.9f)).Yaw(8 * Wave(b + i * .2f) - 6 + 12 * b).Roll(14 * Wave(b * .5f + i * .25f)).Size(World.Dot));
        }
    }

    // 帽子も 飛んだ. Not only theirs: everybody's.
    public static void Hats(Stage s, float b)
    {
        var w = s.World;
        var loose = b - .5f;
        var over = Ease(1.4f, 3.2f, b);
        var center = V(0, 40, 72);
        w.Look(Vector3.Lerp(center + V(0, .4f, -14), center + V(0, 15, -34), over), Vector3.Lerp(center + V(0, .6f, 0), center + V(0, 1.5f, 10), over), Mathf.Lerp(42, 54, over), 10 * over * Wave(b * .125f));
        w.Sky("bsS", center: V(0, .2f, 1));
        for (var i = 0; i < 4; i++)
        {
            var home = center + V((i - 1.5f) * 4.1f, .5f * Wave(b * .5f + i * .25f) - (i % 2) * .7f, i % 2 * -.6f);
            var grab = Pop(.4f, .9f, b - i * .06f);
            new Doll
            {
                Who = "bacd"[i], Bare = loose > i * .08f, Riding = true, Eyes = loose < .1f ? "open" : loose < 1.6f ? "wide" : "happy", Mouth = loose < 1.6f ? "o" : "grin", Nod = V(-18 * grab, 0, 0),
                Left = Vector3.Lerp(V(-13, -9, -4), V(-13, 22, -3), grab), Right = Vector3.Lerp(V(13, -9, -4), V(13, 22, -3), grab)
            }.Put(s, To(home).Size(World.Dot));
            var t = Mathf.Max(0, loose - i * .08f);
            if (t > 0) w.Put(Doll.HatOf(w, "bacd"[i]), To(home + V(.7f * Mathf.Sin(t * 2 + i), .3f + 4.2f * t + 1.5f * t * t, .5f * t)).Roll(24 * Wave(t * .5f)).Yaw(130 * t).Size(World.Dot));
        }
        // From every chimney in town
        for (var i = 0; i < 130 && b > .7f; i++)
        {
            var t = b - .7f - 1.6f * Chance(i, 4);
            if (t < 0) continue;
            var a = 360 * Chance(i) + 55 * t;
            var r = Mathf.Lerp(13, 52, Chance(i, 1)) * (1 + .1f * t);
            var p = center + Quaternion.Euler(0, a, 0) * V(0, -30 + (14 + 13 * Chance(i, 2)) * t, r);
            var clear = Ramp(10, 17, (p - w.Lens.GetPosition()).magnitude);
            w.Put(Doll.HatOf(w, "abcd"[i % 4]), To(p).Yaw(200 * t * (Chance(i, 3) - .5f)).Roll(22 * Wave(t * .4f + Chance(i))).Pitch(16 * Wave(t * .3f)).Size(World.Dot * (1 + .7f * Chance(i, 5)) * Out(0, .4f, t) * clear));
        }
    }

    // 気にしない. What comes down is anybody's.
    public static void Swap(Stage s, float b)
    {
        var w = s.World;
        var center = V(0, 46, 72);
        w.Look(center + V(Mathf.Lerp(-1.5f, 1.5f, b / 3.5f), .9f, -13.6f + .5f * b), center + V(0, 1.1f, 0), 44, 2 * Wave(b * .25f));
        w.Sky("psS", center: V(0, .15f, 1));
        for (var i = 0; i < 4; i++)
        {
            var land = 1.5f + i * .14f;
            var fall = b - land;
            var thud = fall > 0 ? Mathf.Exp(-fall * 6) * Mathf.Cos(fall * 16) : 0;
            var laugh = b > 2 ? Hop(b * 4 + i * .2f) : 0;
            var p = center + V((i - 1.5f) * 4, .4f * Wave(b * .5f + i * .25f) + .18f * laugh - .3f * thud, i % 2 * -.5f);
            var shrug = Pop(0, .4f, b) * Ramp(1.5f, 1.2f, b);
            var up = Pop(land, land + .35f, b);
            var place = To(p).Roll(5 * Wave(b * .5f + i * .25f)).Size(World.Dot, World.Dot * (1 - .1f * thud), World.Dot);
            var hands = Vector3.Lerp(Vector3.Lerp(V(12, -9, -5), V(18, 0, -4), shrug), V(17, 12, -3), up);
            new Doll
            {
                Who = "bacd"[i], Bare = true, Riding = true, Eyes = fall is > -.1f and < .25f ? "tight" : "happy", Mouth = "grin", Nod = V(0, 0, 8 * Wave(b * .5f + i * .5f)),
                Left = V(-hands.x, hands.y, hands.z), Right = hands
            }.Put(s, place);
            // The next one's hat, a size too crooked
            var hat = "acdb"[i];
            w.Put(Doll.HatOf(w, hat), fall < 0 ? To(p + V(.6f * Wave(fall * .5f), 9.5f * -fall / 1.4f, 0)).Roll(20 * Wave(fall * .7f)).Yaw(-120 * fall).Size(World.Dot)
                                                    : place.Roll((i % 2 * 2 - 1) * 9 + 8 * Wave(b * .5f + i * .5f)).Move(0, .8f - 1.5f * thud, 0));
        }
        for (var i = 0; i < 26; i++)
        {
            var p = center + V((Chance(i) - .5f) * 40, 14 - Mathf.Repeat(b * (3 + 2 * Chance(i, 1)) + Chance(i, 2) * 26, 26), 9 + 16 * Chance(i, 3));
            w.Put(Doll.HatOf(w, "abcd"[i % 4]), To(p).Yaw(60 * b + i * 50).Roll(24 * Wave(b * .4f + Chance(i))).Size(World.Dot * 1.2f));
        }
    }

    // ほうきの 先に. Along the stick, from the tail to the tip.
    public static void Tip(Stage s, float b)
    {
        var w = s.World;
        var here = V(12, 50, 84);
        const float Size = World.Dot;
        var tip = here + V(2.95f, -1.2f, 0);
        var go = Ease(0, 2.6f, b);
        var around = Ease(2.6f, 9, b);
        var from = here + V(-4.6f, -.4f, -3.1f);
        var eye = Vector3.Lerp(from, tip + Quaternion.Euler(8, 34 - 62 * around, 0) * V(.2f, .55f, -3.6f - 1.4f * around), go) + V(0, .5f, -3.4f) * Hop(go * .999f);
        var at = Vector3.Lerp(here + V(-3, -1.1f, 0), tip + V(-.1f, .5f + .25f * around, 0), go) + V(0, .9f * Hop(go * .999f), 0);
        w.Look(eye, at, 42);
        w.Sky("vpP", rays: .6f, center: V(.3f, .15f, 1));
        w.Focus((at - eye).magnitude, 1.9f);

        var gaze = Ease(1.2f, 2.2f, b);
        new Doll
        {
            Who = 'a', Riding = true, Eyes = b > 1.6f ? b > 6 ? "star" : "wide" : "open", Mouth = b > 1.6f ? "o" : "smile", Nod = V(8 * gaze, -58 * gaze, 0),
            Left = V(-9, -8, -7), Right = Vector3.Lerp(V(9, -9, -6), V(8, -4, -9), gaze)
        }.Put(s, To(here).Size(Size));

        // The bud comes up on the word and takes a breath on every beat.
        var bud = Pop(1.5f, 2, b);
        if (b > 1.5f)
        {
            var breath = 1 + .16f * Beat(b, .25f) + .06f * (b - 1.5f);
            var stem = w.Model("stem", () => new Voxels(5, 6, 3, V(2.5f, 0, 1.5f)).Box(2, 0, 1, 1, 6, 1, 'g').Box(0, 2, 1, 2, 1, 1, 'G').Box(3, 3, 1, 2, 1, 1, 'G'));
            w.Put(stem, To(tip + V(-.12f, .05f, 0)).Size(Size * bud));
            Toys.Flower(w, To(tip + V(-.12f, .62f * bud, 0)), .06f, .62f * bud * breath, b, face: false);
        }
        // The others lean in to look.
        for (var i = 0; i < 3; i++)
        {
            var come = Out(3 + i * .7f, 4.4f + i * .7f, b);
            if (come <= 0) continue;
            var seat = tip + new[] { V(3.6f, 1, .7f), V(1.2f, 1.5f, 3.2f), V(-1.4f, 2.6f, 3.4f) }[i];
            var away = new[] { V(9, 2, 2), V(4, 6, 8), V(-4, 8, 8) }[i];
            var look = Quaternion.LookRotation(seat - tip - V(0, .9f, 0)).eulerAngles;
            new Doll
            {
                Who = "bcd"[i], Riding = true, Course = 180, Eyes = "wide", Mouth = "o", Left = V(-7, -5, -9), Right = V(7, -5, -9)
            }.Put(s, To(seat + away * (1 - come) + V(0, .12f * Wave(b * .5f + i * .3f), 0)).Yaw(look.y).Pitch(Mathf.DeltaAngle(0, look.x) * .3f).Size(Size));
        }
        // Light gathers from all over.
        for (var i = 0; i < 46 && b > 3.5f; i++)
        {
            var t = Mathf.Repeat(b * .45f + Chance(i), 1);
            var p = tip + V(0, .7f, 0) + Quaternion.Euler(360 * Chance(i, 1) + 90 * t, 360 * Chance(i, 2) + 120 * t, 0) * V(0, 0, 6 * (1 - t) * (1 - t));
            w.Put(Toys.Cube(w, "yYwP"[i % 4]), To(p).Yaw(200 * t).Pitch(120 * t).Size(.09f * (.4f + 1.2f * Hop(t * .98f + .01f)) * Ramp(3.5f, 5, b)));
        }
    }

    // Where the flower opens, and where everybody meets at the end
    public static Vector3 Tip3 => V(0, 64, 96);

    // 花が 咲く. The largest thing in the film, out of the smallest.
    public static void Bloom(Stage s, float b)
    {
        // 花が takes three beats, 咲く is on the fourth, and the ending comes in on the eighth.
        var w = s.World;
        var tip = Tip3;
        var open = Ramp(3, 4.4f, b);
        var size = b < 3 ? 1.1f + .5f * Count(b, 0, 1, 2) + .4f * Beat(b, .2f) : Mathf.Lerp(3, 42, Out(3, 4.9f, b)) * (1 + .02f * Beat(b, .3f) * Ramp(4.5f, 5, b));
        var back = b < 3 ? 8.2f + b * .7f : Mathf.Lerp(10.4f, 118, Out(3, 5.4f, b)) + 6 * Ramp(5, 7, b);
        var turn = -26 + 18 * Ease(3, 7, b);
        var high = b < 3 ? 9 : Mathf.Lerp(9, 31, Ease(3, 5, b));
        var focus = tip + V(0, b < 3 ? .5f : Mathf.Lerp(.5f, -13, Out(3, 5, b)), 0);
        var quake = b > 3 ? 1.6f * Mathf.Exp((3 - b) * 2) * Wave(b * 6) : 0;
        w.Look(focus + Quaternion.Euler(high, turn, 0) * V(0, 0, -back), focus, 46, quake);
        w.Sky(b < 3 ? "vpP" : "bsS", center: V(-.1f, .35f, 1), rays: b < 3 ? .6f : 1);
        w.Waves(999, b < 3.4f ? 0 : 230 * Ease(3.4f, 6.8f, b), tip.x, tip.z);
        w.Glow(.25f + (b > 3 ? 1.6f * Mathf.Exp((3 - b) * 2.2f) : 0));

        // It turns its face to the audience as it opens.
        var place = To(tip).Yaw(turn * .6f).Pitch(-46 * Ease(3, 4.6f, b)).Yaw(30 * Ease(3, 7, b));
        Toys.Flower(w, place, .05f * Mathf.Min(b, 3) + open * .95f, size, b);

        for (var i = 0; i < 4; i++)
        {
            // Around the far side of the bud, then blown off their seats
            var blast = Out(3, 5, b);
            var a = turn + new[] { -68, -24, 24, 68 }[i];
            var near = Quaternion.Euler(0, a, 0) * V(0, -.5f + .5f * (i % 2), 3.3f);
            var far = Quaternion.Euler(0, turn, 0) * V((i - 1.5f) * 34, (i % 3) * 7 - 12, -44);
            var up = Pop(3, 3.5f, b);
            var wave = 4 * Wave(b * 2 + i * .3f);
            new Doll
            {
                Who = "bacd"[i], Riding = true, Eyes = b < 3 ? "star" : "happy", Mouth = b < 3 ? "o" : "grin", Hat = 8 * up * Mathf.Exp(-Mathf.Max(0, b - 3)), Nod = V(b < 3 ? 10 : 0, 0, 0),
                Left = Vector3.Lerp(V(-8, -4, -8), V(-15, 17 + wave, -3), up), Right = Vector3.Lerp(V(8, -4, -8), V(15, 17 - wave, -3), up)
            }.Put(s, To(tip + Vector3.Lerp(near, far, blast)).Yaw(Mathf.Lerp(a, turn, blast)).Size(World.Dot * Mathf.Lerp(1, 2.2f, blast)));
        }
        for (var i = 0; i < 120 && b > 3; i++)
        {
            var t = b - 3 - .5f * Chance(i, 4);
            if (t < 0) continue;
            var way = Quaternion.Euler(-70 + 110 * Chance(i), 360 * Chance(i, 1), 0) * Vector3.back;
            var p = tip + way * (80 * Out(0, 3, t) * (.4f + .6f * Chance(i, 2))) + V(0, -3 * t * t, 0);
            w.Put(Toys.Petal(w, "pPyw"[i % 4]), To(p).Yaw(90 * t + i * 40).Pitch(140 * t + i * 70).Size(.34f));
        }
        if (b is >= 3 and < 3.35f) s.Canvas.Veil('w', 1 - (b - 3) / .35f);
    }
}

} // namespace Bloom
