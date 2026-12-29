using UnityEngine;
using static Bloom.Motion;
using static Bloom.Place;

namespace Bloom {

// After the bloom. Everybody meets on the flower.
static class Ending
{
    const float Size = 40;

    static Vector3 Stage => Finale.Tip3 + V(0, 8, 0);

    // The open flower from its top. The feet of the dancers are at Stage.
    static void Floor(World w, float b)
    {
        Toys.Flower(w, To(Finale.Tip3).Yaw(4 * b), 1, Size * (1 + .015f * Beat(b)), b, false, true);
        w.Put(w.Model("floor", () => Sculptor.Floor(17, 'y', 'o')), To(Stage).Yaw(4 * b).Size(.66f));
        w.Put(w.Model("heart", () => Sculptor.Ball(13, 'y', null, 'o')), To(Stage + V(0, -3.6f, 0)).Yaw(4 * b).Size(.8f, .26f, .8f));
    }

    static void Day(World w, float b, string sky = "bsS")
    {
        w.Sky(sky, center: w.Lens.GetColumn(2) + (Vector4)V(0, .22f, 0));
        w.Waves(999, 999);
    }

    // The step: side to side, a hop on the beat, both hands off everything.
    static Doll Dancer(char who, float b, float phase = 0)
    {
        var side = Mathf.FloorToInt(b) % 2 == 0 ? 1 : -1;
        var t = Mathf.Repeat(b, 1);
        var swing = side * (1 - 2 * Ease(.55f, 1, t));
        var bar = Mathf.Repeat(b, 8);
        var pump = 6 * Hop(b * 2);
        var (left, right) = (V(-17, 6 + 11 * Mathf.Max(0, swing) + pump * .3f, -4), V(17, 6 + 11 * Mathf.Max(0, -swing) + pump * .3f, -4));
        if (bar is >= 4 and < 6)
        {
            // Rolling the hands in front
            var a = b * 2 * Mathf.PI;
            left = V(-5, -5 + 4 * Mathf.Sin(a), -11 + 3 * Mathf.Cos(a));
            right = V(5, -5 - 4 * Mathf.Sin(a), -11 - 3 * Mathf.Cos(a));
        }
        else if (bar is >= 6 and < 7) (left, right) = (V(-22, 14, -2), V(22, 14, -2));
        var clap = Clap(bar);
        if (clap > 0) (left, right) = (Vector3.Lerp(left, V(-3, 25, -4), clap), Vector3.Lerp(right, V(3, 25, -4), clap));
        return new Doll
        {
            Who = who, Eyes = "happy", Mouth = "grin", Left = left, Right = right, Nod = V(0, 0, -9 * swing),
            LeftFoot = V(-5, -20 + 5 * Mathf.Max(0, swing) * Hop(t), -3 * Mathf.Max(0, swing)), RightFoot = V(5, -20 + 5 * Mathf.Max(0, -swing) * Hop(t), -3 * Mathf.Max(0, -swing))
        };
    }

    // The claps of the crowd: three, and three and a half
    static float Clap(float bar) => bar is > 2.75f and < 3.9f ? Mathf.Max(Ramp(2.75f, 3, bar) * Ramp(3.3f, 3.2f, bar), Ramp(3.3f, 3.5f, bar) * Ramp(3.9f, 3.7f, bar)) : 0;

    static Matrix4x4 OnFloor(float x, float z, float b, float yaw = 0)
      => To(Stage + V(x, 2.35f + .55f * Hop(b), z)).Yaw(yaw).Size(World.Dot, World.Dot * (1 + .06f * Hop(b)), World.Dot);

    static void Letters(World w, float b, float radius, float height, float size, float turn)
    {
        var clap = b >= 3 ? Hit(b, .18f, 3, 3.5f) : 0;
        Toys.Title(w, b, i =>
        {
            var a = turn + (i - 3.5f) * 11.5f;
            var hop = 1.2f * Hop(b + i * .12f) * Ramp(3, 2.8f, b) + 2.5f * clap;
            return To(Stage + Quaternion.Euler(0, a, 0) * V(0, height + hop, radius)).Yaw(a).Roll(8 * clap * (i % 2 * 2 - 1)).Size(size);
        });
    }

    public static void Dance(Stage s, float b)
    {
        var w = s.World;
        var turn = Mathf.Lerp(-34, 30, Ease(-1, 9, b));
        w.Look(Stage + Quaternion.Euler(0, turn, 0) * V(0, 5.6f + .5f * b, -17.5f - .4f * b), Stage + V(0, 4.3f, 0), 48, 2 * Wave(b * .125f));
        Day(w, b);
        Floor(w, b);
        Letters(w, b, 26, 10.5f, .56f, turn);
        for (var i = 0; i < 4; i++)
        {
            var spin = 360 * Ease(6 + i * .1f, 7 + i * .1f, b);
            Dancer("cabd"[i], b).Put(s, OnFloor((i - 1.5f) * 4.1f, i is 1 or 2 ? -1.6f : .8f, b, turn * .5f + spin));
        }
        Toys.Confetti(w, b, 110, "pywsGr", 30, .26f);
    }

    // The great witches, and what has become of their sofa
    static void Sofa(Stage s, Matrix4x4 m, float b, float up, string eyes, string mouth)
    {
        var w = s.World;
        w.Put(w.Model("couch", Sculptor.Couch), m);
        for (var i = 0; i < 11; i++)
        {
            // One more flower on every half beat
            var pop = Pop(0, .4f, b - 1 - i * .5f);
            if (pop <= 0) continue;
            var ink = "wpyVs"[i % 5];
            var spot = new[] { V(-60, 14, -16), V(58, 13, -18), V(-46, 27, 9), V(48, 28, 9), V(0, 30, 9), V(-24, 28, 9), V(25, 27, 9), V(-62, 2, -18), V(61, 3, -19), V(-20, -8, -19), V(22, -9, -19) }[i];
            w.Put(w.Model("daisy." + ink, () => Sculptor.Daisy(7, 6, ink, ink == 'y' ? 'o' : 'y')), m.Move(spot).Roll(40 * i + 20 * b).Size(pop * 1.2f));
        }
        for (var i = 0; i < 3; i++)
        {
            var who = "bac"[i];
            var wave = 4 * Wave(b + i * .3f);
            var clap = Clap(b);
            var high = Vector3.Lerp(V(25, 16 + wave, -8), V(4, 6, -20), clap);
            var rest = V(16, -20, -12);
            var hop = 2 * Hop(b + i * .15f) * up;
            new Crone
            {
                Who = who, Eyes = eyes, Mouth = up > .5f ? mouth : "smile", Hat = 3 * Hop(b * 2 + i * .3f) * up, Nod = V(0, 0, 6 * Wave(b * .5f + i * .3f)),
                Left = Vector3.Lerp(V(-rest.x, rest.y, rest.z), V(-high.x, high.y - (clap > 0 ? 0 : 2 * wave), high.z), up), Right = Vector3.Lerp(rest, high, up)
            }.Put(s, m.Move((i - 1) * 35, 31 + hop, -1));
        }
        var cat = w.Model("cat.sit", () => Sculptor.Turn(w.Art["cat.sit"], .7f, 2, 'k'));
        w.Put(cat, m.Move(49, 24, 12).Roll(4 * Wave(b * .5f)).Size(1.15f));
    }

    // 両手が 空いた. They, too, come out through the hole, and out of the flat.
    public static void Couch(Stage s, float b)
    {
        var w = s.World;
        var wall = V(0, 40, 0);
        var fly = Out(.2f, 1.7f, b);
        var place = wall + V(0, -1.6f + .5f * Wave(b * .5f), .4f + 15 * fly + .9f * Mathf.Max(0, b - 1.5f));
        var turn = Mathf.Lerp(26, -20, Ease(1, 8, b));
        w.Look(place + Quaternion.Euler(-4, turn, 0) * V(0, 1.2f, 21 - 2.5f * Ease(1.5f, 7, b)), place + V(0, 1.7f, 0), 46, 2 * Wave(b * .125f));
        Day(w, b);
        w.Light(V(.45f, .75f, .7f));
        var sheet = s.Canvas.Layer(3);
        Bridge.Backdrop(sheet, 15);
        w.Wall(sheet, wall, 0, 9, 1);

        var flat = Mathf.Lerp(.04f, 1, Pop(.35f, 1.1f, b));
        var up = Pop(1.5f, 2, b);
        Sofa(s, To(place).Yaw(180).Roll(3 * Wave(b * .25f)).Pitch(5 * Wave(b * .5f)).Size(World.Dot, World.Dot, World.Dot * flat), b, up, b < 1.5f ? "wide" : "happy", "ah");

        // The apprentices give them an escort.
        for (var i = 0; i < 4; i++)
        {
            var come = Out(3.6f + i * .2f, 5.2f + i * .2f, b);
            if (come <= 0) continue;
            var a = i * 90 + 45 + 36 * (b - 4);
            var orbit = Quaternion.Euler(0, 0, a) * V(10.2f, 0, 0);
            var p = place + V(orbit.x * 1.12f, orbit.y * .74f + 1.8f, -3.5f) + V(0, 0, -26) * (1 - come);
            var wave = 4 * Wave(b * 2 + i * .25f);
            new Doll
            {
                Who = "abcd"[i], Riding = true, Course = 180, Eyes = "happy", Mouth = "grin", Left = V(-16, 12 + wave, -4), Right = V(16, 12 - wave, -4)
            }.Put(s, To(p).Yaw(180).Roll(-20 * Mathf.Cos(a * Mathf.Deg2Rad)).Size(World.Dot));
        }
        Toys.Confetti(w, b, 60, "pywG", 30, .26f);
    }

    // Everyone who has been in the picture, off their hands and on their feet
    public static void Everyone(Stage s, float b)
    {
        var w = s.World;
        var turn = Mathf.Lerp(38, -22, Ease(-1, 9, b));
        w.Look(Stage + Quaternion.Euler(0, turn, 0) * V(0, Mathf.Lerp(17, 7.5f, Out(0, 7, b)), -Mathf.Lerp(48, 30, Out(0, 8, b))), Stage + V(0, 6.2f, 0), 47);
        Day(w, b, "vsS");
        Floor(w, b);
        Letters(w, b, 30, 20.5f, .76f, turn);
        for (var i = 0; i < 4; i++)
            Dancer("cabd"[i], b).Put(s, OnFloor((i - 1.5f) * 4.2f, i is 1 or 2 ? -5.4f : -3.4f, b, turn * .6f));
        for (var i = 0; i < 9; i++)
        {
            // Penguins hold the petals down.
            var a = turn + 180 + (i - 4) * 17;
            var hop = Hop(b + i % 2 * .5f);
            w.Put(w.Model("penguin", () => Sculptor.Turn(w.Art["penguin"], .8f, 2, 'k')), To(Stage + Quaternion.Euler(0, a, 0) * V(0, -.9f + .8f * hop, 13.6f)).Yaw(a + 180).Roll(10 * Wave(b * .5f + i * .5f)).Size(World.Dot * 1.7f));
        }
        for (var i = 0; i < 2; i++)
        {
            var x = i == 0 ? -9.4f : 9.4f;
            w.Put(w.Model(b % 2 < 1 ? "cat.up" : "cat.sit", () => Sculptor.Turn(w.Art[b % 2 < 1 ? "cat.up" : "cat.sit"], .7f, 2, 'k')), To(Stage + Quaternion.Euler(0, turn * .6f, 0) * V(x, .5f * Hop(b * 2), -3.5f)).Yaw(turn * .6f).Size(World.Dot * 1.7f));
        }
        var sofa = Stage + Quaternion.Euler(0, turn * .5f, 0) * V(0, 5.2f + .7f * Wave(b * .25f), 7);
        Sofa(s, To(sofa).Yaw(turn * .5f).Roll(4 * Wave(b * .5f)).Size(World.Dot * 1.25f), b + 8, 1, "happy", "ah");
        var moon = w.Model("moon.awake", () => Sculptor.Ball(27, 'Y', w.Art["moon.awake"], 'y'));
        w.Put(moon, To(Stage + Quaternion.Euler(0, turn, 0) * V(-23, 13 + 1.5f * Hop(b * .5f), 16)).Yaw(turn + 14).Roll(8 * Wave(b * .25f)).Size(.22f));
        for (var i = 0; i < 3; i++)
            w.Put(w.Model("gust", () => Sculptor.Turn(w.Art["gust"], .7f, 2.4f, 'w')), To(Stage + Quaternion.Euler(0, turn, 0) * V(20 + 5 * i, 9 + 4 * (i % 2) + Hop(b + i * .3f), 12 - 6 * i)).Yaw(turn - 10).Roll(8 * Wave(b * .5f + i * .3f)).Size(.2f));
        Toys.Confetti(w, b, 130, "pywsGr", 46, .36f);
    }

    // 花が 咲いた. Down on the square, on every hat, one after the other.
    public static void Crowns(Stage s, float b)
    {
        var w = s.World;
        var ground = Land.Square + V(-14.4f, 0, -2);
        var row = Mathf.Lerp(0, 3, Ease(.1f, 1.4f, b)) * 3.9f;
        var pull = Ease(2.1f, 3.6f, b);
        var x = Mathf.Lerp(row, 14.4f, pull);
        w.Look(ground + V(x + .8f, 4 + 3.4f * pull, -9.5f - 15.5f * pull), ground + V(x, 3.2f + 1.2f * pull, 0), 44, 2 * Wave(b * .25f));
        Day(w, b);
        w.Waves(999, 999, hop: .12f * Beat(b, .22f));
        w.Focus(9.5f + 15.5f * pull, 5);
        var laugh = b is > 2.4f and < 4.4f ? Hop(b * 4) : 0;
        for (var i = 0; i < 4; i++)
        {
            var p = ground + V(i * 3.9f, 2.35f + .3f * Hop(b) + .16f * laugh, 0);
            var bloom = Pop(0, .45f, b - i * .42f);
            var nod = Quaternion.Euler(-5 * bloom, 0, 7 * Wave(b * .5f + i * .5f));
            var place = To(p).Yaw(4 * Wave(b * .25f)).Roll(4 * Wave(b * .5f + i * .5f)).Size(World.Dot);
            var wave = 3 * Wave(b * 2 + i * .2f);
            new Doll
            {
                Who = "abcd"[i], Eyes = b < i * .42f ? "open" : "happy", Mouth = "grin", Nod = nod.eulerAngles,
                Left = Vector3.Lerp(V(-13, -9, -4), V(-15, 9 + wave, -5), bloom), Right = Vector3.Lerp(V(13, -9, -4), V(15, 9 - wave, -5), bloom)
            }.Put(s, place);
            Crown(w, place.Turn(nod).Move(0, 22, -10), i, b, bloom);
        }
        for (var i = 0; i < 3; i++)
        {
            var bloom = Pop(0, .45f, b - 2.5f - i * .3f);
            var place = To(ground + V(17 + i * 5.4f, 3.5f + .5f * laugh + .3f * Hop(b), 1)).Roll(3 * Wave(b * .5f + i * .4f)).Size(World.Dot * 1.12f);
            var wave = 4 * Wave(b * 2 + i * .3f);
            new Crone { Who = "bac"[i], Mouth = "ah", Left = V(-24, 6 + wave, -8), Right = V(24, 6 - wave, -8) }.Put(s, place);
            Crown(w, place.Move(0, 27, -13), i + 4, b, bloom * 1.3f);
        }
        w.Put(w.Model("cat.up", () => Sculptor.Turn(w.Art["cat.up"], .7f, 2, 'k')), To(ground + V(-3.6f, .3f * Hop(b * 2), -.6f)).Size(World.Dot * 1.5f));
        Toys.Confetti(w, b, 70, "pywG", 30, .24f);
    }

    static void Crown(World w, Matrix4x4 m, int i, float b, float size)
    {
        if (size <= 0) return;
        var ink = "pwysVPp"[i];
        w.Put(w.Model("daisy." + ink, () => Sculptor.Daisy(7, 6, ink, ink == 'y' ? 'o' : 'y')), m.Roll(24 * Wave(b * .25f + i * .2f)).Size(1.25f * size));
    }

    // ぱぱぱや. The names go by behind the kick line.
    public static void Line(Stage s, float b)
    {
        var w = s.World;
        w.Look(Stage + V(1.5f * Wave(b * .125f), 4.6f, -16.5f), Stage + V(0, 5.3f, 0), 46);
        Day(w, b);
        Floor(w, b);
        for (var i = 0; i < 4; i++)
        {
            var beat = Mathf.FloorToInt(b * 2);
            var kick = Hop(b * 2) * (beat % 2 == 1 ? 1 : 0);
            var left = beat / 2 % 2 == 0;
            var foot = Vector3.Lerp(V(4, -20, 0), V(6, -8, -17), kick);
            new Doll
            {
                Who = "cabd"[i], Eyes = "happy", Mouth = "grin", Voice = 'b', Left = V(-20, -4, 3), Right = V(20, -4, 3), Nod = V(-4 * kick, 0, 6 * Wave(b * .5f)),
                LeftFoot = left ? V(-foot.x, foot.y, foot.z) : V(-4, -20, 0), RightFoot = left ? V(4, -20, 0) : foot
            }.Put(s, To(Stage + V((i - 1.5f) * 4, 2.35f + .35f * Hop(b * 2), -2)).Size(World.Dot));
        }
        for (var i = 0; i < 2; i++)
            w.Put(w.Model("cat.up", () => Sculptor.Turn(w.Art["cat.up"], .7f, 2, 'k')), To(Stage + V(i == 0 ? -9.2f : 9.2f, .5f * Hop(b * 2 + .5f), -1)).Roll(8 * Wave(b)).Size(World.Dot * 1.5f));
        Toys.Confetti(w, b, 90, "pywsGr", 30, .26f);

        var page = b < 4 ? 0 : 1;
        Signs.Line(w, new[] { "うた", "コーラス" }[page], 120, 9, 'y', "kp", b - page * 4);
        if (page == 0) Signs.Line(w, "VOICEVOX:春日部つむぎ", 120, 27, 'w', "kv", b - .25f);
        else
        {
            Signs.Line(w, "VOICEVOX:四国めたん", 120, 25, 'w', "kt", b - 4.25f);
            Signs.Line(w, "VOICEVOX:雨晴はう", 66, 41, 'w', "kb", b - 4.5f);
            Signs.Line(w, "VOICEVOX:九州そら", 176, 41, 'w', "kg", b - 4.75f);
        }
    }

    // お先に 失礼. The bow from the first verse, and off they go.
    public static void Bow(Stage s, float b)
    {
        var w = s.World;
        // The camera follows them up, then remembers the cat.
        var rise = Ease(4, 5.8f, b);
        var back = Ease(6.1f, 6.9f, b);
        w.Look(Stage + V(0, Mathf.Lerp(3.4f + 1.4f * rise, 2.6f, back), Mathf.Lerp(-13.5f - 2.5f * rise, -12, back)), Stage + V(0, Mathf.Lerp(3.4f + 5 * rise, 1.7f, back), 0), 44);
        Day(w, b, "psY");
        Floor(w, b);
        for (var i = 0; i < 4; i++)
        {
            var bow = Ease(.1f, .8f, b) * (1 - Ease(2.4f, 3.1f, b));
            var leave = Mathf.Max(0, b - 4 - i * .28f);
            var ready = Pop(3 + i * .1f, 3.5f + i * .1f, b);
            var climb = leave * leave;
            var x = (i - 1.5f) * 3.9f;
            var p = Stage + V(x * (1 + .12f * climb) + .8f * climb, 2.35f + 1.2f * ready + 1.9f * climb, -1 + 2.6f * climb);
            var wave = 6 * Wave(b * 2 + i * .2f);
            var up = Pop(3.9f, 4.4f, b);
            var witch = new Doll
            {
                Who = "cabd"[i], Riding = b > 3 + i * .1f, Course = Mathf.Lerp(0, -40, Mathf.Clamp01(leave)), Eyes = bow > .3f ? "shut" : "happy", Mouth = "smile", Nod = V(24 * bow, 0, 0),
                Left = Vector3.Lerp(Vector3.Lerp(V(-13, -9, -2), V(-15, -12, 5), bow), V(-14, -8, -3), ready), Right = Vector3.Lerp(Vector3.Lerp(V(13, -9, -2), V(4, -7, -10), bow), V(13, -8, -3), ready)
            };
            witch.Right = Vector3.Lerp(witch.Right, V(17, 15 + wave, -3), up);
            // The bow bends at the hip, eleven dots below the chin.
            witch.Put(s, To(p).Roll(12 * Mathf.Clamp01(leave)).Size(World.Dot).Move(0, -11, 0).Pitch(-32 * bow).Move(0, 11, 0));
            if (leave > .1f) Toys.Ribbon(w, t =>
            {
                var c = Mathf.Max(0, t) * Mathf.Max(0, t);
                return Stage + V(x * (1 + .12f * c) + .8f * c - 3.4f, 2.35f + 1.2f + 1.9f * c - 1.7f, -1 + 2.6f * c + .6f);
            }, leave, Mathf.Min(leave, 1.1f), "Gpys"[i], .42f, 26);
        }
        // The cat stays, to turn off the light.
        var wink = b > 7.4f;
        w.Put(w.Model(wink ? "cat.blink" : "cat.sit", () => Sculptor.Turn(w.Art[wink ? "cat.blink" : "cat.sit"], .7f, 2, 'k')), To(Stage + V(0, 0, -4.4f)).Yaw(180 * (1 - Ease(5.2f, 5.9f, b))).Size(World.Dot * 1.15f));
        Toys.Confetti(w, b, 60, "pywG", 30, .24f);
        if (b < 6.98f) return;

        // Two claps, two steps, dark
        var cat = w.Project(Stage + V(0, 1, -4.4f));
        var r = Mathf.Lerp(170, 44, Out(7, 7.22f, b)) - 18 * Out(7.5f, 7.7f, b);
        s.Canvas.Iris(cat.x, cat.y, b > 7.86f ? 26 * Ramp(8, 7.86f, b) : r, 'k');
    }

    // The room is empty and the last reverb is still ringing.
    public static void Card(Stage s, float b)
    {
        var g = s.Canvas;
        g.Fill('k');
        var bloom = Pop(.4f, 1, b);
        if (bloom > 0)
        {
            g.Hose(At(120, 52), At(118, 44), At(120, 36), 0, 'g', rim: '\0');
            Props.Flower(g, 120, 27, 12 * bloom, .3f * Wave(b * .125f), 'p');
        }
        void Line(string text, float y, char ink, float at)
        {
            if (b >= at) g.Print(text, 120, y, ink, "", move: i => At(b < at + i * .03f ? float.NaN : 0, 0));
        }
        Line("うた VOICEVOX:春日部つむぎ", 58, 'Y', .5f);
        Line("コーラス VOICEVOX:四国めたん", 73, 'e', 1);
        Line("VOICEVOX:雨晴はう VOICEVOX:九州そら", 87, 'e', 1.25f);
        Line("作詞 作曲 編曲 映像 Claude Opus 5.6", 107, 'E', 1.75f);

        // Not so fast.
        var x = Mathf.Lerp(-30, 280, Ramp(2.6f, 6.6f, b));
        g.Cel("broom", x, 126 + 2 * Wave(b * .5f));
        g.Cel("cat.sit", x + 22, 124 + 2 * Wave(b * .5f));
        // The song file ends at 7.46. Be dark by then.
        g.Veil('k', Ramp(6.2f, 7.2f, b));
    }
}

} // namespace Bloom
