"""Chorus with brass, a trumpet where the words ask for one, and the other apprentices."""
from . import blocks, material as m
from .band import Band


def make():
    b = Band("chorus2", "サビ2", [(m.CHORUS, m.K1)], loud=-12.4)
    blocks.chorus(b, m.K1, m.CH2_L, 2, vel=1.02)
    b.trim(vocal=1.0, organ=-1.5)
    return b.s
