using System;
using UnityEngine;

namespace Bloom {

sealed class Storyboard
{
    readonly struct Shot
    {
        public readonly float Start;
        public readonly Action<Stage, float> Draw;
        public readonly Caption Caption;
        public readonly float Blend;
        public readonly Action<Canvas, Canvas, float> Join;

        public Shot(float start, Action<Stage, float> draw, Caption caption = default,
                    Action<Canvas, Canvas, float> join = null, float blend = 0)
          => (Start, Draw, Caption, Join, Blend) = (start, draw, caption, join, blend);
    }

    static Shot[] Script => new Shot[]
    {
        // Intro
        new(0, Intro.Radio),
        new(16, Intro.Burst),
        new(20, Intro.Title, default, Wipe.Halftone, 1),

        // Verse 1
        new(32, Verse1.Rack, new(100, 118, "k"), Wipe.Slash, .8f),
        new(40, Verse1.Sofa, new(120, 119, "k"), Wipe.PushUp, .6f),
        new(48, Verse1.Tea, new(120, 119, "kb")),
        new(56, Verse1.Sigh, new(172, 119, "kv"), Wipe.Blinds, .7f),
        new(64, Verse1.Windows, new(120, 119, "k"), Wipe.Open, .6f),
        new(72, Verse1.Socks, new(120, 120, "kr"), Wipe.PushLeft, .5f),
        new(80, Verse1.Bow, new(120, 118, "kv"), Wipe.Slash, .6f),
        new(88, Verse1.Vacant, new(158, 78, "kn", scale: 2), Wipe.Halftone, .8f),

        // Pre-chorus 1
        new(96, Pre1.Fingers, new(120, 119, "kr"), Wipe.Open, .7f),
        new(112, Pre1.Dare, new(54, 10, "k", scale: 2)),
        new(120, Pre1.Count),
        new(124, Pre1.Release),

        // Chorus 1
        new(128, Chorus1.Hook1),
        new(132, Chorus1.Hands, new(120, 117, "kr")),
        new(136, Chorus1.Ice, new(120, 119, "kt"), Wipe.PushUp, .4f),
        new(140, Chorus1.Join, new(120, 112, "kv"), Wipe.Slash, .5f),
        new(144, Chorus1.Hook2),
        new(148, Chorus1.Moon, new(120, 118, "kv"), Wipe.PushUp, .5f),
        new(152.5f, Chorus1.Wheel, new(120, 112, "kb")),
        new(160, Chorus1.Hook3, default, Wipe.Star, .7f),
        new(164, Chorus1.Wind, new(120, 119, "kt"), Wipe.Blinds, .5f),
        new(168, Chorus1.Hats, new(120, 120, "kr")),
        new(176, Chorus1.Tip, new(120, 116, "kv"), Wipe.PushLeft, .5f),
        new(185, Chorus1.Bloom, new(120, 116, "kr")),
        // Drop 1
        new(192, Drop1.Rosette),
        new(200, Drop1.Prints),
        new(208, Drop1.KickLine, default, Wipe.PushUp, .3f),
        new(212, Drop1.Notice),
        new(214.5f, Drop1.Laugh),
        new(216, Drop1.Bounce, default, Wipe.Star, .6f),

        // Verse 2
        new(224, Verse2.Book, new(98, 119, "kp"), Wipe.Halftone, .8f),
        new(232, Verse2.Sulk, new(120, 119, "k"), Wipe.PushLeft, .5f),
        new(240, Verse2.Chimney, new(120, 121, "k"), Wipe.Blinds, .5f),
        new(248, Verse2.Platform, new(120, 119, "k"), Wipe.PushUp, .5f),

        // Pre-chorus 2
        new(256, Pre2.Fall, new(120, 112, "kv"), Wipe.PushUp, .3f),
        new(264, Pre2.Count),
        new(268, Pre2.Release),
        // Chorus 2
        new(272, Chorus2.Sunset),
        new(276, Chorus2.Shadows, new(120, 119, "kr"), Wipe.Slash, .5f),
        new(280, Chorus2.Parade, new(62, 12, "k"), Wipe.PushLeft, .4f),
        new(284, Chorus2.Waltz, new(120, 119, "k"), Wipe.Open, .5f),
        new(288, Chorus2.Eclipse),
        new(292, Chorus2.Season, new(120, 6, "kv"), Wipe.PushUp, .5f),
        new(296.5f, Chorus2.Textbook, new(120, 120, "kv")),
        new(304, Chorus2.Drift, default, Wipe.Halftone, 1),
        new(308, Chorus2.Gale, new(120, 119, "kb"), Wipe.Blinds, .5f),
        new(312, Chorus2.Flock, new(120, 121, "kv"), Wipe.Slash, .5f),
        new(320, Chorus2.Tips, new(120, 119, "kv"), Wipe.Open, .6f),
        new(329, Chorus2.Fireworks, new(120, 119, "kr")),
        // Drop 2
        new(336, Drop2.Feet, default, Wipe.PushUp, .3f),
        new(340, Drop2.Rooftop),
        new(344, Drop2.Glimpses),
        new(348, Drop2.Party),

        // Bridge
        new(352, Bridge.Lights, new(120, 8, "k"), Wipe.Open, 1),
        new(360, Bridge.Bump, new(120, 118, "k"), Wipe.PushUp, 1),
        new(368, Bridge.Shrug, new(120, 119, "k")),
        new(376, Bridge.Knock, new(120, 119, "k")),
        new(384, Bridge.Point, new(120, 6, "k")),
        new(396, Bridge.There),

        // The wall is gone.
        new(Score.Solid, Finale.Break),
        new(404, Finale.Hands, new(120, 117, "kr")),
        new(408, Finale.Moon, new(120, 117, "kv")),
        new(412, Finale.Ring, new(120, 118, "kb")),
        new(416, Finale.Street),
        new(420, Finale.Rainbow, new(120, 118, "kb")),
        new(424.5f, Finale.Map, new(120, 118, "k")),
        new(432, Finale.Skywriting),
        new(436, Finale.Wind, new(120, 118, "kt")),
        new(440, Finale.Hats, new(120, 118, "kb")),
        new(444.5f, Finale.Swap, new(120, 118, "kr")),
        new(448, Finale.Tip, new(120, 118, "kv")),
        new(457, Finale.Bloom, new(120, 118, "kr")),

        // Ending
        new(464, Ending.Dance),
        new(472, Ending.Couch, new(120, 118, "kr")),
        new(480, Ending.Everyone),
        new(488, Ending.Crowns, new(120, 118, "kr")),
        new(496, Ending.Line),
        new(504, Ending.Bow, new(120, 118, "kv")),
        new(512, Ending.Card),
    };

    readonly Shot[] _shots = Script;
    readonly Stage _stage;
    readonly Lettering _lettering;
    readonly Canvas _front, _back;

    public Storyboard(Artwork art, Choir choir, Lettering lettering, World world)
    {
        _stage = new Stage(world, choir);
        _lettering = lettering;
        _front = new Canvas(art);
        _back = new Canvas(art);
    }

    // Models are carved on their first appearance. Go through the round half
    // once before the music starts, so that it won't stall in the middle.
    public void Rehearse()
    {
        for (var beat = Score.Solid; beat < Score.Beat(Score.Length); beat++) Play(Score.Time(beat));
    }

    public Canvas Play(float time)
    {
        _stage.Cue(time);
        var i = 0;
        while (i + 1 < _shots.Length && _stage.Beat >= _shots[i + 1].Start) i++;
        var shot = _shots[i];
        var b = _stage.Beat - shot.Start;

        // Scenes in the round leave the sheet clear, and the world shows through.
        _front.Fill('\0');
        _stage.World.Strike();
        _stage.Canvas = _front;
        shot.Draw(_stage, b);
        if (i > 0 && b < shot.Blend)
        {
            // Let the outgoing shot play on beneath the wipe.
            _stage.Canvas = _back;
            _shots[i - 1].Draw(_stage, _stage.Beat - _shots[i - 1].Start);
            shot.Join(_front, _back, b / shot.Blend);
        }
        if (_stage.World.Open) _lettering.Print(_stage.World, shot.Caption, _stage.Beat);
        else _lettering.Print(_front, shot.Caption, _stage.Beat);
        return _front;
    }
}

} // namespace Bloom
