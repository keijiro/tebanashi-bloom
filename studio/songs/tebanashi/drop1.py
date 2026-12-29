"""First drop: the signature tune on chopped voices."""
from . import blocks, material as m
from .band import Band


def make():
    k = m.K1
    b = Band("drop1", "ドロップ1", [(m.TURN, k), (m.TURN_V, k)], loud=-11.7)
    blocks.drop(b, k, 8)
    b["talk"].mel(4, "r:2 Ab4:.25 C5:.25 Eb5:.5 r:1 |", tr=k, vel=96)
    b.laugh(6, k, ("G4", "Bb4", "D5"), beat=2.5)
    return b.s
