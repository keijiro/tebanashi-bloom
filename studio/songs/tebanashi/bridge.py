"""C: a bossa above the clouds, then a finger points the way and the key goes up."""
from . import material as m, sound
from .band import Band
from .blocks import NONE


def make():
    k = m.K1
    b = Band("bridge", "C", [(m.BRIDGE, k), (m.BUILD, k)], loud=-17.8, space="chamber")
    b.use("vocal", rev=0.18, wet=0.5, sing=dict(snap=0.15, vib=0.24, scoop=0.9, keep=0.4))
    b.sing(1, m.BR, m.BR_L, k, 92)
    b.sing(1, "|".join(m.BR.split("|")[:8]) + "|", " ".join(m.BR_L.split()[:10]), k, 90, name="whisper")
    b.trim(whisper=2)
    bossa = ["x..x..x...x..x..", "..x..x..x..x..x."]
    b.chords("nylon", 1, bossa * 4 + ["x..x..x...x..x..", "x..x..x...x..x..", "x...............", NONE], 82, centre=62, lo=50, hi=74)
    b.bassline(1, ["R-----5-R-----5-"] * 7 + ["R-----5-R-----a-"], 92, name="upright", floor=31)
    b.bassline(9, ["R-r.R-r.R-r.R-r.", "R-r.R-r.R-r.R-r.", "R.R.R.R.R.R.RRRR", "R..............."], 92, grow=0.2)
    b.grid("rim", 1, 8, 37, ["x..x..x...x..x..", "..x..x..x..x...."], 84)
    b.grid("shaker", 1, 10, 82, ["xogoxogoxogoxogo"], 84)
    b.grid("conga", 1, 8, 63, ["......x.......xx"], 80), b.grid("conga", 1, 8, 64, ["x.......x..x...."], 80)
    b.grid("kick", 1, 8, 36, ["x.....o.x.....o."], 74), b.trim(kick=-6)
    b.hold("pad", 1, 8, (64, 80, 72, 90), centre=66, lo=55, hi=80)
    b["flute"].mel(4, "r:.5 F5:.5 Ab5:.25 C6:.5 Bb5:.75 r:.25 G5:.25 Bb5:.25 C6:.25 Bb5:.5 |", tr=k, vel=92)
    b["flute"].mel(6, "r:.5 D5:.25 F5:.5 G5:.25 Bb5:.5 r:.5 E5:.25 G5:.25 Bb5:.5 Db6:.5 |", tr=k, vel=94)
    b["vibes"].mel(7, "r:2 Eb5:.5 G5:.25 Ab5:.25 C6:1 |", tr=k, vel=88)
    b["pizz"].mel(2, "r:3 G4:.25 B4:.25 D5:.25 F5:.25 |", tr=k, vel=88), b["pizz"].mel(8, "r:3.25 F5:.25 Ab5:.25 C6:.25 |", tr=k, vel=90)
    # the build
    b.use("saw", level=-10, synth=dict(bright=0.6, decay=0.12, dark=800))
    b.chords("saw", 9, ["X--.x--.x--.x--.", "X--.x--.x--.x--.", "X.x.X.x.X.x.XxXx", "X..............."], 84, centre=67, lo=55, hi=81, grow=0.3)
    b["snare"].roll(9, 0, 4, 38, 40, 58, step=0.5), b["snare"].roll(10, 0, 4, 38, 56, 78, step=0.5), b["snare"].roll(11, 0, 4, 38, 72, 112, step=0.25)
    b.grid("snare", 12, 1, 38, "X.............XX", 104), b.crash(12, vel=92, key=55, d=1)
    b["strings"].mel(9, "F5:2 G5:2 | A5:2 C6:2 | D6:2 E6:1 F#6:1 | A6:.5 r:3.5 |", tr=k, dyn=(80, 100, 118))
    b.rise(9, 2.96, 98), b["shine"].add(44, 3, 72, 90)
    b.crowd(10, ["r:3 E4:1 | F#4:3 r:1 |", "r:3 G4:1 | A4:3 r:1 |", "r:3 C5:1 | D5:3 r:1 |"], "らあ", k, 100)
    b.crowd(12, ["E5:.25 E5 A4:.5 r:3 |", "C#5:.25 C#5 A4:.5 r:3 |"], "あっち", k, 108, who=(1, 2))
    b["slap"].mel(12, "r:3 D2:.25 F#2:.25 A2:.25 C#3:.25 |", tr=k, vel=100)
    return b.s
