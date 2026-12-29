"""The drop with the hook on top of it, and good-bye: お先に失礼."""
from . import blocks, material as m
from .band import Band


def make():
    k = m.K2
    b = Band("finale", "エンディング", [(m.TURN, k), (m.TURN, k), (m.TURN_END, k)], loud=-11.8)
    b.use("vocal", sing=dict(snap=0.42, vib=0.2, scoop=0.7))
    b.sing(1, m.HOOK, m.HOOK_L, k, 104), b.sing(5, m.HOOK, m.HOOK_L, k, 106)
    b.sing(3, "C5:.5 C5:.25 Bb4:.5 G4:.25 G4:.5 Bb4:.5 C5:.5 r:1 |", "りょおてが あいた", k, 104)
    b.sing(7, "C5:.5 C5:.25 Eb5:.5 C5:.25 D5:.5 Eb5:.5 r:1.5 |", "はなが さいた", k, 106)
    for i in (1, 5):
        b.sing(i, m.HOOK_START, "てばなし", k, 94, name="double")
        b.sing(i, m._H, "ぶるうむ", k, 96, name="harmony"), b.crowd(i, "r:1.5 C5:.5 E5:.5 D5:.25 C5:.25 r:1 |", "ぶるうむ", k, who=(1, 2))
    blocks.drop(b, k, 8, vel=1.03, chops=False)
    tune = m.SCAT.split("|")
    for i in (2, 4, 6, 8):
        b["chop"].mel(i, tune[(i - 1) % 4] + "|", tr=k + 12, vel=106)
    b.claps(1, 5, 3)
    b.chords("brass", 1, ["X..X..X.x.x.x..."] * 8, 98, centre=70, lo=58, hi=83)
    b.laugh(7, k, ("C4", "Eb4", "G4"), beat=2.5)
    # the band goes home one by one
    scat = " ".join(m.SCAT_L.split()[:4])
    b.crowd(9, "|".join(tune[:2]) + "|", scat, k, 100)
    b.chords("harpsi", 9, ["x..x..x.x.x.x...", "x..x..x.x.x.x...", "x..x..x.x.x.x...", "X..............."], 90, centre=68, lo=56, hi=82)
    b.bassline(9, ["R..8..R.8.r.5.a.", "R..8..R.8.r.5.a.", "R..8..R.8.r.5.a.", "R..............."], 98, name="slap")
    b.grid("hands", 9, 2, 39, ["....X.......X..."], 96), b.grid("shaker", 9, 3, 82, ["xogoxogoxogoxogo"], 84), b.crash(9, vel=94)
    b.sing(11, "G4:.5 C5:.25 C5:.5 Bb4:.75 r:2 | B4:.5 B4:.25 D5:.5 E5:.75 r:2 |", "おさきに しつれえ", k, 100)
    b["vibes"].mel(11, "r:2.5 G5:.25 Bb5:.25 C6:.25 Eb6:.25 G6:.5 |", tr=k, vel=92)
    b.grid("kick", 12, 1, 36, "X...............", 104)
    b.claps(12)
    return b.s
