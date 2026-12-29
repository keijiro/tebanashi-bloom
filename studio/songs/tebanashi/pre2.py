"""2B: half as long as the first time."""
from . import material as m
from .band import Band
from .blocks import lift


def make():
    k = m.K1
    b = Band("pre2", "2B", [(m.PRE_B, k)], loud=-15.3)
    b.use("vocal", sing=dict(snap=0.5, vib=0.12))
    b.sing(1, m.P2, m.P2B_L, k, 104)
    b.crowd(1, "r:2 C5:.5 C5:.25 E5:.75 r:.5 |", "おちる", k, 92, who=(1, 2))
    b.crowd(2, "r:2 F5:.5 D5:.25 B4:.75 r:.5 |", "まさか", k, 100, who=(1, 2))
    b.crowd(3, ["C5:.5 C5 C5 C5 C5 C5 r:1 |", "G4:.5 G4 G4 G4 G4 G4 r:1 |", "E4:.5 E4 E4 E4 E4 E4 r:1 |"], "さんにいいち", k, 96)
    b.crowd(4, ["Bb4:.25 Bb4 r:3.5 |", "F4:.25 F4 r:3.5 |", "A4:.25 A4 r:3.5 |"], "ぱっ", k, 104)
    lift(b, 1, 4, k)
    b.eddy("harpsi", 1, 3, 74, centre=74, lo=62, hi=88, grow=0.25)
    b.hold("strings", 1, 3, (84, 100, 116), centre=74, lo=62, hi=88, pick=(-1, -2))
    b.grid("kick", 1, 2, 36, ["X...X...X...X..."], 98), b.grid("clap", 1, 2, 39, ["....x.......x..."], 92)
    b.grid("shaker", 1, 3, 82, ["xogoxogoxogoxogo"], 84), b.breaks(1, 2, 90)
    b["shine"].add(12, 3, 72, 80)
    return b.s
