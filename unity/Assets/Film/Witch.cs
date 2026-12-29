using UnityEngine;
using static Bloom.Motion;

namespace Bloom {

// An apprentice witch: cels for the head and the dress, hoses for the limbs.
// Points are measured in dots from the chin, where the head meets the body.
sealed class Witch
{
    public char Who = 'a';

    public Vector2 Left = At(-13, 9), Right = At(13, 9);
    public Vector2 LeftFoot = At(-4, 20), RightFoot = At(4, 20);
    public float Elbow = 3, Knee = 2;

    public string Eyes = "open", Mouth, Brow;
    public Vector2 Look;            // turns the face within the head
    public Vector2 Head;            // moves the head on the shoulders
    public float Hat;               // lifts the hat
    public bool Bare;               // no hat
    public bool ArmsBehind;
    public bool ArmsBelow;          // the head comes down over them in a bow
    public bool Rear;               // turns her back to the camera
    public char Voice;              // sings along with another part

    public bool Riding;
    public float Sag, Wag;          // the broom under the load, and its tail

    public void Draw(Stage s, float x, float y)
    {
        var g = s.Canvas;
        var dye = g.Dress(Who.ToString());
        Vector2 P(Vector2 p) => At(x + p.x, y + p.y);

        if (ArmsBehind) Arms(g, x, y, dye);
        Hair(s, x + Head.x, y + Head.y, dye);
        if (Riding) Broom(g, x, y + 10, Sag, Wag);
        Leg(g, P(At(-3, 9)), P(LeftFoot), dye, -Knee);
        Leg(g, P(At(3, 9)), P(RightFoot), dye, Knee);
        if (Rear) Arms(g, x, y, dye);
        g.Cel(Rear ? "body.rear" : "body", x, y, dye);
        if (ArmsBelow) Arms(g, x, y, dye);
        if (Rear) Behind(g, x + Head.x, y + Head.y, dye);
        else Front(s, x + Head.x, y + Head.y, dye);
        if (!ArmsBehind && !ArmsBelow && !Rear) Arms(g, x, y, dye);
    }

    public void DrawHead(Stage s, float x, float y)
    {
        var dye = s.Canvas.Dress(Who.ToString());
        Hair(s, x, y, dye);
        Front(s, x, y, dye);
    }

    void Front(Stage s, float x, float y, Costume dye)
    {
        s.Canvas.Cel("face", x, y, dye);
        Face(s, x + Look.x, y + Look.y, dye);
        s.Canvas.Cel(Who + ".bangs", x, y, dye);
        if (!Bare) s.Canvas.Cel("hat", x, y - Hat, dye);
    }

    void Behind(Canvas g, float x, float y, Costume dye)
    {
        g.Cel(Who + ".rear", x, y, dye);
        if (!Bare) g.Cel("hat", x, y - Hat, dye, true);
    }

    void Hair(Stage s, float x, float y, Costume dye)
    {
        if (Who == 'b')
        {
            // The drills are springs. They lag half a beat behind the head.
            var swing = Wave(s.Beat * .5f + .2f) * 1.4f;
            s.Canvas.Cel("b.tail", x - 13 + swing, y - 5, dye);
            s.Canvas.Cel("b.tail", x + 13 + swing, y - 5, dye, true);
        }
        s.Canvas.Cel(Who + ".back", x, y, dye);
    }

    void Face(Stage s, float x, float y, Costume dye)
    {
        var g = s.Canvas;
        g.Cel("blush", x, y);
        g.Cel("eyes." + Lids(s, Who, Eyes), x, y, dye);
        if (Brow != null) g.Cel("brow." + Brow, x, y);
        g.Cel("mouth." + Lips(s, Voice == 0 ? Who : Voice, Mouth), x, y);
    }

    // Blinks are spread out so that no two witches share one.
    public static string Lids(Stage s, char who, string eyes)
      => eyes == "open" && (s.Time * .37f + who * .39f) % 1 < .045f ? "shut" : eyes;

    // Singing goes before any expression.
    public static string Lips(Stage s, char voice, string rest) => s.Choir[voice, s.Time] switch
    {
        '-' => rest ?? "smile",
        'n' or 'x' => "flat",
        var vowel => vowel.ToString()
    };

    void Arms(Canvas g, float x, float y, Costume dye)
    {
        Arm(g, x, At(x - 5, y + 4), At(x + Left.x, y + Left.y), dye);
        Arm(g, x, At(x + 5, y + 4), At(x + Right.x, y + Right.y), dye);
    }

    void Arm(Canvas g, float x, Vector2 shoulder, Vector2 hand, Costume dye)
    {
        var elbow = (shoulder + hand) / 2;
        // Hands that meet over the hat go around the face, not across it.
        var lift = Mathf.Clamp01((shoulder.y - hand.y - 20) / 10);
        var side = Mathf.Sign(shoulder.x - x);
        elbow.x = Mathf.Lerp(elbow.x, x + side * 31, lift * Mathf.Clamp01(1.3f - Mathf.Abs(hand.x - x) / 16));
        if (lift <= 0) elbow.y = Mathf.Max(elbow.y, shoulder.y) + Elbow;
        g.Hose(shoulder, elbow, hand, 1, (char)dye[(byte)'6']);
        Hand(g, hand);
    }

    public static void Hand(Canvas g, Vector2 p)
    {
        var (x, y) = (Canvas.Snap(p.x), Canvas.Snap(p.y));
        g.Rect(x - 3, y - 2, 7, 5, 'k');
        g.Rect(x - 2, y - 3, 5, 7, 'k');
        g.Rect(x - 2, y - 2, 5, 5, 'f');
        g.Dot(x - 2, y + 2, 'F');
        g.Dot(x - 1, y + 2, 'F');
    }

    static void Leg(Canvas g, Vector2 hip, Vector2 foot, Costume dye, float knee)
    {
        var bend = (hip + foot) / 2 + At(knee, 0);
        g.Hose(hip, bend, foot, 1, (char)dye[(byte)'8'], (char)dye[(byte)'9']);
        var (x, y) = (Canvas.Snap(foot.x), Canvas.Snap(foot.y));
        var toe = knee < 0 ? 1 : 0;
        g.Rect(x - 2 - toe, y, 6, 3, 'k');
    }

    // The stick bends under a landing and the tail wags like a dog's.
    public static void Broom(Canvas g, float x, float y, float sag = 0, float wag = 0, bool flip = false)
    {
        var side = flip ? -1 : 1;
        g.Stick(At(x - 20 * side, y - sag), At(x, y + sag), At(x + 29 * side, y - 2 - sag));
        g.Cel("broom.tail", x - 19 * side, y + wag - sag, null, flip);
    }
}

} // namespace Bloom
