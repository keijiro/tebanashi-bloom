"""Four bars of drop that fall into the clouds."""
from . import blocks, material as m
from .band import Band


def make():
    k = m.K1
    b = Band("drop2", "ドロップ2", [(m.TURN, k)], loud=-11.6)
    blocks.drop(b, k, 4, last="")
    b.chords("brass", 1, ["X..X..X.x.x.x...", "X..X..X.x.x.x...", "X..X..X.x.x.x...", "X..............."], 98, centre=70, lo=58, hi=83)
    return b.s
