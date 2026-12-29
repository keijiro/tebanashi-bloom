"""A small radio plays the signature; then the door opens and the band is in the room."""
from . import material as m, sound
from .band import Band
from .blocks import BACK, FOUR, OFF, fill


def make():
    k = m.K1
    b = Band("intro", "イントロ", [(m.TURN, k), (m.TURN_V, k)], loud=-15.2)
    b.s.bus.insert(0, sound.radio(b.s, 14))
    b.crowd(1, m.SCAT, m.SCAT_L, k, 100)
    b.chords("harpsi", 1, ["x..x..x.x.x.x..."] * 8, 88, centre=68, lo=56, hi=82)
    b.bassline(1, ["R..r..8.R...5.a.", "R..r..8.R...5.a.", "R..r..8.R...5.a.", "R..r..8........."], 92)
    b.grid("hands", 1, 3, 39, [BACK], 88)
    b.grid("shaker", 1, 3, 82, ["xogoxogoxogoxogo"], 84)
    fill(b, 4, "toms"), b.grid("snare", 4, 1, 38, "............X.XX", 96)
    # the room
    tune = m.SCAT.split("|")
    b["strings"].mel(5, "|".join(tune[:3]) + "|" + tune[3] + "|", tr=k + 12, dyn=(104, 100, 108, 112))
    b.chords("brass", 5, ["x..x..x.........", "x..x..x...x.x...", "x..x..x.........", "x..x..x...x.x.x."], 96, centre=70, lo=58, hi=83)
    b.bassline(5, ["R..8..R.8.r.5.a.", "R..8..R.8.r.5.a.", "R..8..R.8.r.5.a.", "R..8..r.R.8.R.a."], 100, name="slap")
    b.use("saw", level=-12, synth=dict(bright=0.5, dark=1200))
    b.chords("saw", 5, ["X--X--X-X-X-X---"] * 4, 88, centre=66, lo=54, hi=80)
    b.chords("cut", 5, ["..x...x...x..xx."] * 4, 84, centre=72, lo=62, hi=84, top=3)
    b.breaks(5, 4, 100, busy=True)
    b.grid("kick", 5, 4, 36, [FOUR], 102), b.grid("snare", 5, 3, 38, [BACK], 100), b.grid("clap", 5, 4, 39, [BACK], 92)
    b.grid("hats", 5, 4, 46, [OFF], 88), b.grid("tamb", 5, 4, 54, ["xogoxogoxogoxogo"], 84)
    b.crash(5, vel=104), b.drop_noise(5)
    fill(b, 8, "snare")
    b["vibes"].mel(8, "r:2 D5:.25 E5:.25 G#5:.25 B5:.25 D6:.5 r:.5 |", tr=k, vel=96)
    return b.s
