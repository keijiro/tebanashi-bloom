"""Chorus in B flat."""
from . import blocks, material as m
from .band import Band


def make():
    b = Band("chorus1", "サビ1", [(m.CHORUS, m.K1)], loud=-12.7)
    blocks.chorus(b, m.K1, m.CH1_L, 1)
    return b.s
