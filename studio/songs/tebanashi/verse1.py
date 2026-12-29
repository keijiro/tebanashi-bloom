"""1A: bass, breakbeat and harpsichord. The holes between the words belong to the others."""
from . import material as m
from .band import Band
from .blocks import NONE, fill


def make():
    k = m.K1
    b = Band("verse1", "1A", [(m.VERSE_A, k), (m.VERSE_B, k)], loud=-16.9, space="room")
    b.use("vocal", sing=dict(snap=0.7, vib=0.1, scoop=0.8))
    b.sing(1, m.V1, m.V1_L, k, 96), b.sing(9, m.V1B, m.V1B_L, k, 98)
    line = ["R..r..8.r.5.7.8.", "R..r..8.....6.a.", "R..r..8.r.5.7.8.", "R..r..8.r.6.8.a.",
            "R..r..8.r.5.7.8.", "R..r..8.r.7.5.a.", "R..r..8.r.5.7.a."]
    b.bassline(1, line + ["R..R....r.3.5.a."], 98), b.bassline(9, line + ["R-------R.R.R.R."], 100)
    b.breaks(1, 7, 98), b.breaks(9, 7, 100, busy=True)
    b.grid("kick", 1, 7, 36, ["X......x..x....."], 96), b.grid("kick", 9, 7, 36, ["X.x....x..x....."], 98)
    b.grid("snare", 9, 7, 38, ["....X.......X..."], 88)
    b.grid("shaker", 1, 16, 82, ["xogoxogoxogoxogo"], 82)
    comp = ["..x..x....x..x..", "x..x............", "..x..x....x..x..", "x..x............", "..x..x....x..x..", "x..x..x...x.x...", "..x..x....x..x..",
            "x..x..x........."]
    b.chords("harpsi", 1, comp, 84, centre=68, lo=57, hi=81), b.chords("harpsi", 9, comp[:7] + ["X-------........"], 86, centre=68, lo=57, hi=81)
    b.chords("ep", 1, ["x-------..x-----"] * 16, 70, centre=60, lo=50, hi=73)
    # answers
    b["flute"].mel(2, "r:1.5 A5:.25 B5:.25 D6:.5 r:.25 B5:.25 A5:.5 F#5:.5 |", tr=k, vel=96)
    b.laugh(4, k, ("F#4", "A4", "D5"), beat=2)
    b["vibes"].mel(6, "r:.5 B5:.25 G5:.25 D5:.5 E5:.25 G5:.25 r:.5 B5:.25 A5:.25 G5:.25 E5:.25 D5:.5 |", tr=k, vel=94)
    b["vibes"].mel(8, "r:1.5 D5:.25 F5:.25 G#5:.5 B5:.5 r:1 |", tr=k, vel=94)
    b.crowd(8, ["G#4:.25 G#4:.25 G#4:.25 G#4:.25 r:3 |", "B4:.25 B4:.25 B4:.25 B4:.25 r:3 |", "E4:.25 E4:.25 E4:.25 E4:.25 r:3 |"], "もくもく", k, 96)
    b.crowd(9, "r:1 C5:.25 D5:.25 E5:.5 r:2 |", "あらら", k, 92, who=(1,))
    b["flute"].mel(10, "r:2.25 D6:.25 B5:.25 A5:.25 F#5:.5 A5:.5 |", tr=k, vel=94)
    b.chords("brass", 12, ["......x-..x.x...", NONE], 90, centre=70, lo=58, hi=82)
    b["clav"], b["cut"]
    b.chords("clav", 9, ["x..x..x..xx...x.", "..xx..x..x..x.x."] * 3 + ["x..x..x..xx...x.", NONE], 82, centre=62, lo=52, hi=75, top=3)
    b.chords("cut", 9, ["..x...x...x..xx."] * 7 + [NONE], 80, centre=72, lo=62, hi=84, top=3)
    b.claps(14, beat=2.5)
    b["vibes"].mel(13, "r:2.5 E5:.25 G5:.25 A5:.25 C6:.25 E6:.5 |", tr=k, vel=94)
    b["strings"].mel(15, "r:2 A5:.5 C6:.5 D6:.5 E6:.5 | D6:2 G5:.25 A5 C6 D6 F6:1 |", tr=k, dyn=(80, 100, 112))
    b.crash(9, vel=84, key=57)
    fill(b, 8, "snare", 0.85), b.grid("snare", 16, 1, 38, "X.......x.xxX.XX", 90), b.grid("kick", 16, 1, 36, "X.......x...x...", 96)
    b.trim(vocal=-1.2, brk=2.5, shaker=2, harpsi=1.5, clav=1, cut=1.5)
    return b.s
