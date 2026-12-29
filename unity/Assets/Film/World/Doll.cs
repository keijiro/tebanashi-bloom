using UnityEngine;
using static Bloom.Motion;
using static Bloom.Place;

namespace Bloom {

// The apprentice in the round. She is posed in the same dots as the drawing,
// from the chin, with up for down and a third number for depth. The audience
// is on the side of minus z.
sealed class Doll
{
    public char Who = 'a';

    public Vector3 Left = V(-13, -9, -2), Right = V(13, -9, -2);
    public Vector3? LeftFoot, RightFoot;
    public float Elbow = 3;

    public string Eyes = "open", Mouth;
    public Vector3 Nod;             // pitch, yaw and roll of the head
    public float Hat;
    public bool Bare;
    public char Voice;

    public bool Reaching;           // the scene has something else for the right hand

    public bool Riding;
    public float Course;            // bearing of the broom against the body; at zero she sits sidesaddle
    public float Swing;             // legs and drills trail behind

    public void Put(Stage s, Matrix4x4 m)
    {
        var w = s.World;
        var dress = Who.ToString();
        var head = m.Turn(Quaternion.Euler(Nod));

        w.Put(w.Model("body", () => Sculptor.Turn(w.Art["body"], .85f), dress), m);
        PutHead(s, head);
        if (Riding) w.Put(Broom(w), m.Move(0, -12, 0).Yaw(Course));

        // Straddling the stick spreads the feet to its sides.
        var astride = Riding ? Mathf.Abs(Mathf.Sin(Course * Mathf.Deg2Rad)) : 0;
        var seat = Riding ? -2.5f * (1 - astride) : 0;
        Leg(w, m, V(-3.4f, -10, seat), LeftFoot ?? V(-4 - 3 * astride, -20 + astride, seat * 1.6f + Swing), -1);
        Leg(w, m, V(3.4f, -10, seat), RightFoot ?? V(4 + 3 * astride, -20 + astride, seat * 1.6f + Swing * .8f), 1);
        Arm(w, m, V(-6, -4, 0), Left);
        Arm(w, m, V(6, -4, 0), Right, !Reaching);
    }

    void PutHead(Stage s, Matrix4x4 m)
    {
        var w = s.World;
        var dress = Who.ToString();
        w.Put(w.Model("head." + Who, () => Sculptor.Head(w.Art, Who), dress), m);
        if (!Bare) w.Put(HatOf(w, Who), m.Move(0, Hat, 0));
        if (Who == 'b')
        {
            var drill = w.Model("drill", () => Sculptor.Turn(w.Art["b.tail"]), dress);
            var lag = Wave(s.Beat * .5f + .2f) * 7;
            w.Put(drill, m.Move(-13, 5, 1 + Swing * .3f).Roll(lag));
            w.Put(drill, m.Move(13, 5, 1 + Swing * .3f).Roll(lag));
        }

        // The skin begins seven dots in front of the axis.
        var front = m.Move(0, 0, -7.1f);
        void Feature(string cel, Matrix4x4 at) => w.Put(w.Model(cel, () => Sculptor.Plate(w.Art[cel]), dress), at);
        Feature("blush", front.Move(0, 0, .5f));
        Feature("eyes." + Witch.Lids(s, Who, Eyes), front);
        Feature("mouth." + Witch.Lips(s, Voice == 0 ? Who : Voice, Mouth), front);
    }

    void Arm(World w, Matrix4x4 m, Vector3 shoulder, Vector3 hand, bool ball = true)
    {
        var elbow = (shoulder + hand) / 2;
        var lift = Mathf.Clamp01((hand.y - shoulder.y - 20) / 10);
        var side = Mathf.Sign(shoulder.x);
        elbow.x = Mathf.Lerp(elbow.x, side * 26, lift * Mathf.Clamp01(1.3f - Mathf.Abs(hand.x) / 16));
        if (lift <= 0) elbow += V(side * Elbow * .5f, -Elbow, 0);
        Hose(w, m, shoulder, elbow, hand, 3, "6", null, Who.ToString());
        if (ball) w.Put(Hand(w), m.Move(hand));
    }

    void Leg(World w, Matrix4x4 m, Vector3 hip, Vector3 foot, float side)
    {
        Hose(w, m, hip, (hip + foot) / 2 + V(side * 1.5f, 0, -2), foot, 3, "8", "9", Who.ToString());
        w.Put(w.Model("shoe", () => new Voxels(5, 3, 8, V(2.5f, 1.5f, 5.5f)).Box(0, 0, 0, 5, 3, 8, 'k')), m.Move(foot));
    }

    public static Mesh Hand(World w) => w.Model("hand", () => new Voxels(6, 6, 6, Vector3.one * 3).Ball(Vector3.one * 3, 3.1f, 'f'));

    public static Mesh HatOf(World w, char who) => w.Model("hat", () => Sculptor.Turn(w.Art["hat"]), who.ToString());

    public static Mesh Broom(World w) => w.Model("broom", () =>
    {
        var tail = Sculptor.Turn(w.Art["broom.tail"], lying: true);
        var broom = new Voxels(72, tail.Height, tail.Depth, V(41, tail.Height * .5f, tail.Depth * .5f));
        for (var z = 0; z < tail.Depth; z++)
            for (var y = 0; y < tail.Height; y++)
                for (var x = 0; x < tail.Width; x++) broom[x, y, z] = tail[x, y, z] == 'k' ? 'o' : tail[x, y, z];
        var (j, k) = (tail.Height / 2 - 1, tail.Depth / 2 - 1);
        return broom.Box(20, j, k, 50, 1, 2, 'c').Box(20, j + 1, k, 50, 1, 2, 'C');
    });

    // Beads on a curve, end to end. Any overlap would fight over the stripes.
    public static void Hose(World w, Matrix4x4 m, Vector3 a, Vector3 bend, Vector3 b, int width, string ink, string stripe, string dress = null)
    {
        Vector3 At(float t) => Vector3.Lerp(Vector3.Lerp(a, bend, t), Vector3.Lerp(bend, b, t), t);
        var length = Vector3.Distance(a, bend) + Vector3.Distance(bend, b);
        var n = Mathf.Clamp(Mathf.CeilToInt(length / 2.2f), 1, 24);
        for (var i = 0; i < n; i++)
        {
            var (p, q) = (At((float)i / n), At((i + 1f) / n));
            var c = (stripe != null && i % 2 == 1 ? stripe : ink)[0];
            var bead = w.Model("bead." + width + c, () => new Voxels(width, 2, width, V(width * .5f, 1, width * .5f)).Box(0, 0, 0, width, 2, width, c), dress);
            var way = q - p;
            if (way.sqrMagnitude < 1e-6f) continue;
            w.Put(bead, m.Move((p + q) / 2).Turn(Quaternion.FromToRotation(Vector3.up, way)).Size(1, way.magnitude * .5f, 1));
        }
    }
}

// A great witch, by the same measures as Elder
sealed class Crone
{
    public char Who = 'a';
    public string Eyes = "happy", Mouth = "smile";
    public Vector3 Left = V(-17, -24, -8), Right = V(17, -24, -8);
    public Vector3 Nod;
    public float Hat;

    public void Put(Stage s, Matrix4x4 m)
    {
        var w = s.World;
        var dress = "elder." + Who;
        var wide = Who == 'b' ? 5 : 0;
        w.Put(w.Model("robe." + Who, () => Sculptor.Robe(29, 14 + wide, 20 + wide), dress), m);

        var head = m.Turn(Quaternion.Euler(Nod));
        w.Put(w.Model("crone." + Who, () => Sculptor.Crone(w.Art, Who), dress), head);
        w.Put(w.Model("elder.hat", () => Sculptor.Turn(w.Art["elder.hat"]), dress), head.Move(0, Hat, 0));
        void Feature(string cel, float z) => w.Put(w.Model(cel, () => Sculptor.Plate(w.Art[cel]), dress), head.Move(0, 0, z));
        Feature("elder.eyes." + Eyes, -12.2f);
        Feature("elder.mouth." + Mouth, -12.2f);
        if (Who == 'b') Feature("elder.glasses", -13.4f);
        w.Put(w.Model("nose." + Who, () => Sculptor.Turn(w.Art["elder." + Who + ".nose"]), dress), head.Move(0, 0, -13));

        for (var i = -1; i <= 1; i += 2)
        {
            var hand = i < 0 ? Left : Right;
            var shoulder = V(i * (12 + wide), -7, 0);
            Doll.Hose(w, m, shoulder, (shoulder + hand) / 2 + V(i * 5, -2, 0), hand, 5, "6", null, dress);
            w.Put(Doll.Hand(w), m.Move(hand).Size(1.3f));
            w.Put(w.Model("slipper", () => new Voxels(8, 5, 12, V(4, 2.5f, 8)).Box(0, 0, 0, 8, 5, 12, 'k')), m.Move(i * 9, -29, -14));
        }
    }
}

} // namespace Bloom
