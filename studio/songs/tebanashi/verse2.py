"""2A: electro funk. A filter bass, a talking synth, and the voice close to the ear."""
from . import material as m
from .band import Band
from .blocks import NONE, fill


def make():
    k = m.K1
    b = Band("verse2", "2A", [(m.VERSE_C, k)], loud=-15.7, space="room")
    b.use("vocal", sing=dict(snap=0.75, vib=0.08, scoop=0.8))
    b.sing(1, m.V2, m.V2_L, k, 98)
    b.sing(1, m.V2, m.V2_L, k, 94, name="whisper")
    b.use("acid", synth=dict(low=170, high=2300, decay=0.12, q=3.4, wob=[(12, 14, 2), (14, 16, 4)]))
    b.bassline(1, ["R.r8..R.r.8.7.8.", "R.r8..R...6.8.a.", "R.r8..R.r.8.7.8.", "R---------------",
                   "R.r8..R.r.8.7.8.", "R.r8..R.r.7.5.a.", "R.r8..R.r.8.5.a.", "R.R.R.R.R-------"], 104, name="acid")
    b.bassline(1, ["R-----R---......"] * 7 + ["R-------R-------"], 84, name="sub"), b.trim(sub=-3)
    b.grid("kick", 1, 7, 36, ["X..x..X...x.....", "X..x..X......x.."], 104)
    b.grid("snare", 1, 7, 38, ["....X.......X..."], 100), b.grid("clap", 1, 7, 39, ["....X.......X..x"], 100)
    b.grid("trap", 1, 8, 42, ["x.xxx.x.x.xxx.x.", "x.x.x.xxx.x.x.xx"], 86), b.grid("trap", 1, 8, 46, ["..............x.", "......x........."], 82)
    b.grid("bell", 1, 8, 56, ["x..x..x...x.x...", "..x..x..x..x..x."], 84)
    b.chords("clav", 1, ["..x..xx..x..x.x.", "x..x..x..xx....."] * 3 + ["..x..xx..x..x.x.", NONE], 86, centre=62, lo=52, hi=75, top=3)
    b.chords("ep", 1, ["x-----..x-......", "x-----.........."] * 3 + ["x-----..x-......", "X-------X-------"], 74, centre=62, lo=52, hi=75)
    b["talk"].mel(2, "r:1.75 A4:.25 C5:.25 D5:.5 r:.25 F#5:.25 E5:.25 D5:.5 |", tr=k, vel=100)
    b["talk"].mel(6, "r:.5 D5:.25 E5:.5 G5:.25 r:.5 B4:.25 D5:.25 E5:.25 G5:.25 E5:.5 r:.5 |", tr=k, vel=100)
    # いじいじ, sampled and stuttered
    b.use("chop", level=-9, synth=dict(words="いじ", base=70))
    b["chop"].mel(4, "r:1.5 C5:.25 A4:.25 C5:.25 A4:.25 C5:.125 C5 C5 C5 A4 A4 A4 A4 r:.5 |", tr=k, vel=100)
    b.laugh(4, k, ("F#4", "A4", "D5"), beat=2.5)
    b.crowd(6, ["r:2 G4:.25 G4 r:.5 G4:.25 G4 r:.5 |", "r:2 B4:.25 B4 r:.5 B4:.25 B4 r:.5 |"], "ふわふわ", k, 96, who=(1, 2))
    b.trim(crowd1=-1, crowd2=-1)
    b["strings"].mel(7, "r:2 A5:.5 C6 D6 F6 | E6:2 A5:.25 C6 E6 F#6 A6:1 |", tr=k, dyn=(84, 104, 114))
    b.crash(1, vel=88, key=57), fill(b, 8, "snare"), b.grid("kick", 8, 1, 36, "X...X...X.......", 100)
    b.trim(trap=1.5, clav=1.5, talk=1)
    return b.s
