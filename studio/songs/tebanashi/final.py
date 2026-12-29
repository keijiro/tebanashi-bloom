"""Last chorus, a whole tone up."""
from . import blocks, material as m
from .band import Band


def make():
    b = Band("final", "大サビ", [(m.CHORUS, m.K2)], loud=-12)
    blocks.chorus(b, m.K2, m.CH3_L, 3, vel=1.05)
    b.trim(vocal=1.4, organ=-1.5, brass=-1, chip=-1.5)
    return b.s
