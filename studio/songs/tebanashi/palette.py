"""Hybrid instruments. Keep the player's timing, touch and a little of the original attack."""
import numpy as np

from studio.mix import chorus, eq
from studio.render import PRE, SR

from .sound import TAU, ease, layer, put


def pluck(x, *, part):
    """Velocity-sensitive FM mallet with a second, slightly sharp tine and a quiet plectrum."""
    out = np.zeros_like(x)
    for a, b, key, velocity, _ in part.played:
        t = np.arange(round((b - a + .14) * SR)) / SR
        f, v = 440 * 2 ** ((key - 69) / 12), velocity / 100
        p = TAU * f * t
        index = (.26 + 1.55 * np.exp(-t / .043)) * v
        tone = np.sin(p + index * np.sin(2.001 * p))
        tine = np.sin(2.007 * p + .74 * v * np.exp(-t / .08) * np.sin(3 * p))
        env = ease(t / .002) * np.exp(-t / .28) * ease((b - a + .14 - t) / .14)
        pan = .53 * np.sin(key * 2.4)
        y = (tone + .42 * np.exp(-t / .11) * tine) * env * v ** 1.6
        put(out, y[:, None] * np.sqrt([1 - pan, 1 + pan]), round((PRE + a) * SR))
    y = layer(out, eq(x, [("hp", 1800), ("lp", 7000)]), .23)
    return chorus(y, .24, rate=.38, depth=.0013)


def rubber(x, *, part):
    """A tipped-up pitch attack and a short, opening filter on each picked bass note."""
    pop = part.name == "slap"
    out = np.zeros((len(x), 1))
    for a, b, key, velocity, _ in part.played:
        t = np.arange(round((b - a + .03) * SR)) / SR
        f, v = 440 * 2 ** ((key - 69) / 12), velocity / 100
        p = TAU * f * (t + (.003 if pop else .001) * v * (1 - np.exp(-t / .012)))
        bright = v ** 2 * np.exp(-t / (.042 if pop else .085))
        y = np.sin(p) + .53 * np.sin(2 * p + .3) + .26 * np.sin(3 * p)
        y += bright * (.49 * np.sin(5 * p) + .32 * np.sin(7 * p) + .18 * np.sin(11 * p))
        env = ease(t / .002) * ease((b - a + .03 - t) / .042) * np.exp(-t / (.21 if pop else .46))
        put(out, (np.tanh(1.45 * y) * v ** 1.5 * env)[:, None], round((PRE + a) * SR))
    pick = eq(x, [("hp", 800 if pop else 490), ("lp", 4100)])
    return layer(out, pick.mean(axis=1, keepdims=True), .22 if pop else .14).repeat(2, axis=1)


def ensemble(x, *, part):
    """Three drifting voices. A soft swell for the string lines, a pitch scoop and a bite for the horns."""
    horn = part.name == "brass"
    rng = np.random.default_rng(38 if horn else 42)
    out = np.zeros_like(x)
    release = .068 if horn else .16
    for a, b, key, velocity, _ in part.played:
        t = np.arange(round((b - a + release) * SR)) / SR
        f, v = 440 * 2 ** ((key - 69) / 12), velocity / 100
        attack = .009 if horn else min(.08, (b - a) * .4)
        env = ease(t / attack) * ease((b - a + release - t) / release)
        swell = np.sin(np.pi * np.minimum(1, t / (b - a)))
        env *= (.53 + .47 * np.exp(-t / .13)) if horn else (.74 + .26 * swell)
        bend = -.083 * np.exp(-t / .024) if horn else -.012 * np.exp(-t / .05)
        bright = (.25 + .75 * np.exp(-t / .095)) if horn else (.15 + .22 * swell)
        tone = np.zeros((len(t), 2))
        for side in (-1, 0, 1):
            drift = .0035 * np.sin(TAU * rng.uniform(3.8, 5.1) * t + rng.uniform(0, TAU))
            hz = f * (1 + side * .006 + bend + drift * ease(t / .28))
            p = TAU * np.cumsum(hz) / SR + rng.uniform(0, TAU)
            y = np.sin(p) + bright * (.62 * np.sin(2 * p) + .41 * np.sin(3 * p) + .22 * np.sin(5 * p))
            tone += y[:, None] * np.sqrt([1 - .91 * side, 1 + .91 * side])
        put(out, tone * (env * v ** 1.7)[:, None], round((PRE + a) * SR))
    texture = eq(x, [("hp", 650), ("lp", 5500)])
    return layer(out, texture, .36 if horn else .32)
