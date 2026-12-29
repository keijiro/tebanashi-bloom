"""1B: fingers let go one by one; whispers count along."""
from . import material as m
from .band import Band
from .blocks import lift


def make():
    k = m.K1
    b = Band("pre1", "1B", [(m.PRE_A, k), (m.PRE_B, k)], loud=-15.8)
    b.use("vocal", sing=dict(snap=0.5, vib=0.12))
    b.sing(1, m.P1, m.P1_L, k, 98), b.sing(5, m.P2, m.P2_L, k, 104)
    echo = "r:2 " + m.P1.split("|")[0].replace("r:2.5", "r:.5") + "|"
    whisper = [echo, "r:2 G4:.5 B4:.25 B4:.75 r:.5 |", "r:2 A4:.5 C5:.25 C5:.75 r:.5 |", "r:2 A4:.25 C5:.25 C5:.5 E5:.5 r:.5 |"]
    for i, (text, words) in enumerate(zip(whisper, m.P1_L.split()), 1):
        b.sing(i, text, words, k, 96, name="whisper")
    b.crowd(5, "r:2 C5:.5 C5:.25 E5:.75 r:.5 |", "こわい", k, 92, who=(1, 2))
    b.crowd(6, "r:2 F5:.5 D5:.25 B4:.75 r:.5 |", "まさか", k, 100, who=(1, 2))
    b.crowd(7, ["C5:.5 C5 C5 C5 C5 C5 r:1 |", "G4:.5 G4 G4 G4 G4 G4 r:1 |", "E4:.5 E4 E4 E4 E4 E4 r:1 |"], "さんにいいち", k, 96)
    b.crowd(8, ["Bb4:.25 Bb4 r:3.5 |", "F4:.25 F4 r:3.5 |", "A4:.25 A4 r:3.5 |"], "ぱっ", k, 104)
    lift(b, 1, 8, k)
    b.eddy("harpsi", 1, 6, 70, centre=72, lo=60, hi=86, grow=0.25)
    b.chords("ep", 1, ["x-------x-------"] * 6, 72, centre=62, lo=52, hi=75)
    b.hold("strings", 1, 7, (60, 84, 100, 116), centre=72, lo=60, hi=88, pick=(-1, -2))
    b.grid("kick", 1, 4, 36, ["X.......X.......", "X.......X..x...."], 96), b.grid("kick", 5, 2, 36, ["X...X...X...X..."], 98)
    b.grid("clap", 1, 6, 39, ["....x.......x..."], 90)
    b.grid("shaker", 1, 7, 82, ["xogoxogoxogoxogo"], 84), b.breaks(3, 4, 86)
    b["shine"].add(28, 3, 72, 80)
    return b.s
