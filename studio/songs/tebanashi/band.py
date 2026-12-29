"""The players: patches, their place in the mix, and the way they turn chord symbols into patterns."""
from functools import partial

from studio import harmony as hm
from studio.score import Section

from . import palette, sound, vocal
from .song import CROWD, SINGER

BPM, SWING = 128, 0.56            # sixteenths lean back a little
STD, ROOM, NINE, DANCE = (128, 2), (128, 8), (128, 25), (128, 26)
CARRIER = ("pk", 11990, -26, 12)      # VOICEVOX leaves a faint tone at half its sampling rate
VOICE = dict(patch=(1, 81), expr=True, glide=30, gate=0.97, accent=0, human=(3, 0))
SUS = dict(expr=True, legato=True, human=(6, 4))
NOISE = dict(gate=1.0, accent=0, human=(0, 0), swing=False)

PLAYERS = {
    # drums
    "kick": dict(patch=STD, drum=True, level=-4.7, rev=0, human=(0, 3), eq=[("hp", 24)], synth=sound.kick),
    "snare": dict(patch=ROOM, drum=True, level=-6.4, rev=.075, human=(2, 4), synth=sound.snare,
                  eq=[("hp", 135), ("pk", 3200, -.8, 1), ("hs", 8200, -2)]),
    "clap": dict(patch=NINE, drum=True, level=-13, rev=.13, human=(4, 5), width=1.3, eq=[("hp", 630)], synth=sound.hands),
    "hands": dict(patch=STD, drum=True, level=-8.8, rev=.20, human=(3, 3), width=1.5, eq=[("hp", 410)], synth=sound.hands),
    "brk": dict(patch=ROOM, drum=True, level=-12.5, rev=.05, human=(4, 7), fx=[sound.loop], width=.7),
    "hats": dict(patch=STD, drum=True, level=-15.5, pan=.16, rev=.035, human=(2, 6), synth=sound.hats,
                 eq=[("hp", 3400), ("pk", 7600, -2, 1.4)]),
    "trap": dict(patch=NINE, drum=True, level=-15, pan=-.16, rev=.045, human=(0, 5), eq=[("hp", 3500)], synth=sound.hats),
    "rim": dict(patch=STD, drum=True, level=-14, pan=0.25, rev=0.2, human=(4, 5), eq=[("hp", 300)]),
    "tamb": dict(patch=STD, drum=True, level=-19, pan=-0.4, rev=0.1, human=(4, 7),
                 eq=[("hp", 2000), ("pk", 6861, -6, 8), ("pk", 7699, -9, 8), ("pk", 12350, -9, 10)]),
    "shaker": dict(patch=STD, drum=True, level=-17, pan=0.45, rev=0.06, human=(4, 8), eq=[("hp", 2500)]),
    "bell": dict(patch=NINE, drum=True, level=-20, pan=0.35, rev=0.12, human=(2, 5), eq=[("hp", 500)]),
    "conga": dict(patch=STD, drum=True, level=-16, pan=-0.35, rev=0.12, human=(5, 7), eq=[("hp", 150), ("pk", 400, -2, 1)]),
    "cymbals": dict(patch=STD, drum=True, level=-16.8, pan=-0.12, rev=0.2, width=1.2, eq=[("hp", 350)]),
    "toms": dict(patch=ROOM, drum=True, level=-12, rev=0.13, human=(3, 5), width=1.3, eq=[("hp", 70), ("pk", 350, -3, 1)]),
    # low end
    "bass": dict(patch=(0, 33), level=-6.8, rev=0, human=(3, 4), gate=.86, duck=.33, synth=palette.rubber,
                 eq=[("hp", 35), ("pk", 235, -2.5, 1), ("pk", 900, 2, 1), ("lp", 4900)]),
    "slap": dict(patch=(0, 37), level=-7.8, rev=0, human=(2, 5), gate=.72, duck=.4, synth=palette.rubber,
                 eq=[("hp", 85), ("pk", 315, -2, 1), ("hs", 3200, -1)]),
    "upright": dict(patch=(0, 32), level=-8, rev=0.06, human=(5, 5), gate=.9, eq=[("hp", 38), ("pk", 200, -2, 1)]),
    "sub": dict(patch=(8, 80), level=-8, rev=0, human=(0, 0), gate=.96, duck=.64, eq=[("hp", 28), ("lp", 700)], synth=sound.sub),
    "acid": dict(patch=(8, 38), level=-7, rev=0, human=(0, 4), gate=.8, duck=.4, eq=[("hp", 34), ("pk", 350, -2, 1)], synth=sound.wah),
    # guitars
    "cut": dict(patch=(8, 28), level=-13.5, drive=4, pan=-0.6, rev=0.08, human=(3, 7), strum=4, gate=0.7,
                eq=[("hp", 300), ("pk", 2600, 1.5, 1)]),
    "nylon": dict(patch=(0, 24), level=-8.5, pan=-0.3, rev=0.18, human=(6, 6), strum=8, gate=0.85, eq=[("hp", 120), ("pk", 250, -2, 1)]),
    # keys
    "harpsi": dict(patch=(0, 6), level=-11.5, pan=.22, rev=.15, human=(4, 6), strum=4, gate=.74, width=1.5, duck=.19,
                   eq=[("hp", 230), ("pk", 2700, -2.3, .9), ("lp", 8700)], synth=palette.pluck),
    "clav": dict(patch=(0, 7), level=-13.5, pan=.4, rev=.08, human=(3, 7), gate=.56, drive=5, duck=.2,
                 eq=[("hp", 260), ("lp", 4400)], chorus=.22),
    "ep": dict(patch=(8, 4), level=-12, pan=-.2, rev=.17, human=(5, 6), strum=4, width=1.45, duck=.3, chorus=.32,
               eq=[("hp", 175), ("pk", 400, -2, 1), ("lp", 5900)]),
    "organ": dict(patch=(0, 17), level=-17, pan=-0.35, rev=0.16, human=(3, 5), gate=0.7, duck=.2, eq=[("hp", 280), ("lp", 7000)]),
    "vibes": dict(patch=(11, 11), level=-11.5, pan=0.25, rev=0.28, human=(4, 6), width=1.2, eq=[("hp", 250)], delay=(0.75, 0.3, 0.22)),
    "celesta": dict(patch=(0, 8), level=-12, pan=-0.25, rev=0.3, human=(3, 5), width=1.2, eq=[("hp", 400)], delay=(0.75, 0.35, 0.25)),
    # synths
    "saw": dict(patch=(11, 100), push=22, level=-6, rev=0.14, human=(0, 3), gate=.9, width=1.68, duck=.57, accent=0,
                eq=[("hp", 190), ("pk", 420, -2, .9), ("pk", 2600, -1.5, .8)], synth=sound.supersaw),
    "chop": dict(patch=(0, 54), level=-4, rev=0.2, human=(0, 3), gate=0.92, width=1.2, delay=(0.75, 0.35, 0.22), duck=.15, synth=sound.chop),
    "chip": dict(patch=(1, 80), level=-17, pan=0.1, rev=0.15, human=(0, 4), gate=0.5, width=1.4, chorus=.4, duck=.4,
                 eq=[("hp", 600), ("lp", 7000)], delay=(0.75, 0.35, 0.3)),
    "talk": dict(patch=(0, 87), level=-10, pan=-0.12, rev=0.12, human=(0, 3), gate=0.92, eq=[("hp", 200)], delay=(0.75, 0.3, 0.2), synth=sound.talk),
    # strings, brass, winds
    "strings": dict(patch=(0, 48), level=-11.7, pan=-.17, rev=.22, vib=8, width=1.28, duck=.23, synth=palette.ensemble,
                    eq=[("hp", 280), ("pk", 2300, -2, .9)], **SUS),
    "strings2": dict(patch=(1, 48), level=-16, push=-44, pan=.33, rev=.22, vib=6, duck=.23, synth=palette.ensemble,
                     eq=[("hp", 250), ("pk", 2300, -2, .9)], **SUS),
    "pad": dict(patch=(11, 51), push=-198, level=-15.5, rev=0.25, width=1.5, eq=[("hp", 240), ("pk", 450, -3, .8), ("lp", 8000)], duck=.4, **SUS),
    "pizz": dict(patch=(0, 45), level=-13, pan=-0.35, rev=0.22, human=(5, 6), eq=[("hp", 200)]),
    "brass": dict(patch=(8, 61), level=-11.6, pan=.2, rev=.12, human=(4, 5), gate=.72, width=1.3, duck=.22,
                  eq=[("hp", 220), ("pk", 1300, -2, .9)], synth=palette.ensemble),
    "trumpet": dict(patch=(1, 56), level=-10, pan=.15, rev=.17, human=(4, 5), vib=14, chorus=.24,
                    eq=[("hp", 430), ("lp", 4800)], delay=(.75, .3, .24)),
    "flute": dict(patch=(0, 73), level=-10.5, pan=0.2, rev=0.28, human=(5, 5), vib=16, eq=[("hp", 300)], delay=(0.75, 0.3, 0.2)),
    # noises
    "riser": dict(patch=(12, 122), level=-13, rev=0.12, width=1.3, synth=sound.riser, **NOISE),
    "fall": dict(patch=(12, 122), level=-15, rev=0.2, width=1.4, synth=partial(sound.riser, down=True), **NOISE),
    "shine": dict(patch=(5, 124), level=-20, pan=0.3, rev=0.3, width=1.4, eq=[("hp", 1500)], **NOISE),
    # voices
    "vocal": dict(level=-2.6, rev=.095, comp=(-19, 2.6, .009, .065),
                  eq=[CARRIER, ("hp", 150), ("pk", 420, -1.2, .9), ("pk", 1000, -1.4, .8), ("hs", 6200, 3.5)], **VOICE),
    "double": dict(level=-14, pan=.46, rev=.17, push=13, comp=(-21, 3), fx=[vocal.tame],
                   eq=[CARRIER, ("hp", 330), ("pk", 1200, -2, .9), ("lp", 6700)], **VOICE),
    "harmony": dict(level=-11.5, pan=-.42, rev=.18, push=5, comp=(-18, 3), eq=[CARRIER, ("hp", 250), ("pk", 2700, -2, 0.8)], **VOICE),
    "whisper": dict(level=-13, pan=0.25, rev=0.14, push=8, comp=(-18, 4), eq=[CARRIER, ("hp", 350), ("hs", 6000, 2)], width=1.0, **VOICE),
}
for _i, (_pan, _push) in enumerate(((-0.6, 8), (0.6, 14), (0.05, 18)), 1):
    PLAYERS[f"crowd{_i}"] = dict(level=-11, pan=_pan, rev=0.2, push=_push, comp=(-18, 3), eq=[CARRIER, ("hp", 260), ("pk", 2700, -1.5, 0.8)], **VOICE)
SINGING = {"vocal": dict(role="lead"), "double": dict(role="double", keep=.38, vib=.10, rate=4.8, scoop=.27, snap=.62),
           "harmony": dict(keep=0.2, vib=0.09, rate=5.0), "whisper": dict(keep=0.4, vib=0.05),
           "crowd1": dict(keep=0.42, vib=0.05, rate=5.8, snap=0.7), "crowd2": dict(keep=0.5, vib=0.04, rate=4.9, snap=0.7),
           "crowd3": dict(keep=0.35, vib=0.05, rate=5.3, snap=0.7)}
SINGERS = {"vocal": SINGER, "double": SINGER, "harmony": SINGER, "whisper": "四国めたん（ヒソヒソ）", **{f"crowd{i + 1}": c for i, c in enumerate(CROWD)}}


def shift(chart, key):
    """Transpose a chart, keeping the lengths."""
    out = []
    for bar in chart.strip(" |").split("|"):
        cs = (c.partition(":") for c in bar.split())
        out.append(" ".join(hm.transpose(c, key) + sep + d for c, sep, d in cs))
    return " | ".join(out)


class Band:
    """A Section with players that appear when they are first called."""

    def __init__(self, name, title, segments, *, loud=-14, space="plate", bus=(), wet=1.0, gap=0.0):
        chart = " | ".join(shift(c, k) for c, k in segments)
        bars = chart.count("|") + 1
        self.s = Section(name, title=title, bars=bars, tempo=BPM, swing=SWING, swing_unit=0.5, space=space, loud=loud, chart=chart,
                         wet=wet, gap=gap, bus=[*bus, sound.glue])
        self.beats, self.parts = 4 * bars, {}

    def __getitem__(self, name):
        return self.parts.get(name) or self.use(name)

    def use(self, name, base=None, sing=None, wet=0.42, **over):
        """Call a player, with changes to the preset. A dict given as synth changes the arguments of its synthesizer."""
        kw = PLAYERS[base or name] | over
        opts, synth = kw.pop("synth", None), PLAYERS[base or name].get("synth")
        p = self.parts[name] = self.s.part(name, kw.pop("patch"), **kw)
        if synth:
            p.mix["fx"].insert(0, partial(synth, part=p, **(opts if isinstance(opts, dict) else {})))
            # The synthesizer replaces the stem, so equalise after it.
            bands, p.mix["eq"] = p.mix["eq"], []
            p.mix["fx"].append(partial(sound.eq, bands=bands))
        if name in SINGERS:
            p.mix.update(vocal=True, singer=SINGERS[name], tune=vocal.delivery(**SINGING[name] | (sing or {})))
            if name == "vocal":
                p.mix["lead"] = True
                p.mix["fx"].append(vocal.lead_fx(self.s, p, wet))
        if name in ("riser", "fall", "shine"):
            p.mix["ignore"] = True
        chords = name in ("saw", "strings", "strings2", "brass", "harpsi", "pad")
        if chords or name in ("sub", "bass", "slap", "acid"):
            p.mix["automation"] = partial(sound.pocket, part=p, depth=p.mix["duck"], chords=chords)
            p.mix["duck"] = 0
        return p

    def trim(self, **db):
        """Move the levels of players that are already there."""
        for name, v in db.items():
            self.parts[name].mix["level"] += v

    def fade(self, name, points):
        """Gain automation in dB: [(beat, dB), ...]"""
        import numpy as np
        from studio.mix import db
        from studio.render import PRE, SR
        ts, gs = [self.s.time(b) + PRE for b, _ in points], [g for _, g in points]
        self.parts[name].mix["fx"].append(lambda x: x * db(np.interp(np.arange(len(x)) / SR, ts, gs))[:, None])

    # ---- harmony -------------------------------------------------------------------------------------------------------
    def chord(self, t):
        return next((c for c in self.s.chart if c[0] - 1e-6 <= t < c[0] + c[1] - 1e-6), self.s.chart[-1])

    def end(self, t):
        c = self.chord(t)
        return c[0] + c[1]

    def _steps(self, bar, pats, step=0.25):
        """-> (time, character, length with its ties); one pattern to a bar, in the order given"""
        text, out = "".join(pats).replace(" ", ""), []
        if len(text) * step % 4:
            raise ValueError(f"{self.s.name}: pattern of {len(text)} steps does not fill whole bars: {pats}")
        for i, c in enumerate(text):
            if c == "-" and out:
                out[-1][2] += step
            elif c not in ".-":
                out.append([4 * (bar - 1) + i * step, c, step])
        return out

    def chords(self, name, bar, pats, vel=80, centre=64, lo=52, hi=78, grow=0.0, top=None):
        """Chord rhythm. X x o g: accent to ghost; P p: the next chord, pushed; top keeps only the highest voices."""
        p, prev = self[name], None
        w, steps = dict(X=1.16, x=1.0, o=0.8, g=0.5, P=1.16, p=1.0), self._steps(bar, pats)
        for t, c, d in steps:
            at = self.end(t) if c in "Pp" and self.end(t) < self.beats else t
            stop = self.end(at) if at < self.beats else self.beats
            prev = hm.voicing(self.chord(at)[2], prev, centre=centre, lo=lo, hi=hi)
            v = vel * w[c] * (1 + grow * (t - steps[0][0]) / (steps[-1][0] - steps[0][0] + 1))
            for n in sorted(prev)[-(top or 9):]:
                p.add(t, min(d, stop - t), n, min(124, v))
        return p

    def bassline(self, bar, pats, vel=94, floor=28, name="bass", grow=0.0):
        """R r root, 8 octave, 5 fifth, 7 seventh, 3 third, 6 sixth, a/A half a step below/above the next root, n the next root, g ghost."""
        p, steps = self[name], self._steps(bar, pats)
        for t, c, d in steps:
            r, q, b = hm.parse(self.chord(t)[2])
            low = lambda pc: floor + (pc - floor) % 12
            root, tones = low(b), hm.Q[q][0]
            find = lambda *ks: next((k for k in ks if k in tones), 0)
            nxt = low(hm.parse(self.chord(self.end(t))[2])[2]) if self.end(t) < self.beats else root
            n = {"R": root, "r": root, "g": root, "8": root + 12, "5": low(r) + find(7, 6, 8), "7": low(r) + find(10, 11, 9, 7),
                 "3": low(r) + find(4, 3, 5), "6": low(r) + find(9, 7, 6), "a": nxt - 1, "A": nxt + 1, "n": nxt}[c]
            v = vel * {"R": 1.08, "g": 0.45, "r": 0.9}.get(c, 0.95) * (1 + grow * (t - steps[0][0]) / (steps[-1][0] - steps[0][0] + 1))
            stop = self.end(t) if c != "n" else self.end(min(self.end(t), self.beats - .1))
            p.add(t, min(d, stop - t) * (0.5 if c == "g" else 1), n, min(124, v))

    def eddy(self, name, bar, bars, vel=78, centre=72, cell=(0, 2, 1, 3, 2, 4), lo=58, hi=86, step=0.25, grow=0.0, group=3):
        """An arpeggio that turns in threes against the four of the bar."""
        p, prev, last = self[name], None, None
        a, n = 4 * (bar - 1), round(4 * bars / step)
        for i in range(n):
            t = a + i * step
            if self.chord(t) != last:
                last = self.chord(t)
                prev = sorted(hm.voicing(last[2], prev, centre=centre, lo=lo, hi=hi))
            k = cell[i % len(cell)]
            p.add(t, step, prev[k % len(prev)] + 12 * (k // len(prev)), (vel + 14 * (i % group == 0)) * (1 + grow * i / n))

    def hold(self, name, bar, bars, dyn, centre=66, lo=55, hi=80, vel=84, pick=None):
        """Sustained, voice-led chords; common tones are tied."""
        p, prev, a, z = self[name], None, 4 * (bar - 1), 4 * (bar - 1 + bars)
        for t, d, sym in self.s.chart:
            if not a - 1e-6 <= t < z - 1e-6:
                continue
            prev = hm.voicing(sym, prev, centre=centre, lo=lo, hi=hi)
            for n in (prev if pick is None else [sorted(prev)[i] for i in pick]):
                tied = next((m for m in p.notes if m.p == n and abs(m.t + m.d - t) < 1e-6), None)
                if tied:
                    tied.d += min(d, z - t)
                else:
                    p.add(t, min(d, z - t), n, vel)
        p.dyns.append((a, z, [float(x) for x in dyn]))

    # ---- rhythm --------------------------------------------------------------------------------------------------------
    def grid(self, name, bar, bars, key, pats, vel=96, step=0.25):
        """One pattern per bar, in turn."""
        pats = [pats] if isinstance(pats, str) else pats
        for i in range(bars):
            pat = pats[i % len(pats)].replace(" ", "")
            if len(pat) * step != 4:
                raise ValueError(f"{self.s.name}/{name}: {pat!r} is not one bar")
            self[name].grid(bar + i, pat, key, vel=vel, step=step)

    def kit(self, name, bar, bars, rows, vel=96):
        """Several keys of one kit at once: {key: patterns}"""
        for key, pats in rows.items():
            self.grid(name, bar, bars, key, pats, vel)

    def breaks(self, bar, bars, vel=96, busy=False):
        """The sampled drummer."""
        self.kit("brk", bar, bars, {
            36: ["X.x....x..x.....", "X.x....x..x..x.."] if not busy else ["X.x....x..x.....", "X.x..x....x..x.."],
            38: ["....X..g.g..X..g", "....X..g.g..X.gx"],
            42: ["x.x.x.x.x.x.x.x.", "x.x.x.x.x.x.x..."], 46: ["................", "..............x."]}, vel)

    def claps(self, *bars, beat=3.0, vel=112):
        """Two free hands."""
        for bar in bars:
            for t in (beat, beat + 0.5):
                self["hands"].add(4 * (bar - 1) + t, .25, 39, vel)

    def crash(self, bar, beat=0.0, vel=96, key=49, d=2):
        self["cymbals"].add(4 * (bar - 1) + beat, d, key, vel)

    def rise(self, bar, bars, vel=90, key=60):
        self["riser"].add(4 * (bar - 1), 4 * bars, key, vel)

    def drop_noise(self, bar, bars=1.5, vel=90):
        self["fall"].add(4 * (bar - 1), 4 * bars, 60, vel)

    # ---- voices --------------------------------------------------------------------------------------------------------
    def sing(self, bar, text, lyric, key, vel=100, name="vocal", dyn=None):
        self[name].mel(bar, text, lyric=lyric, tr=key, vel=vel, dyn=dyn)

    def crowd(self, bar, texts, lyric, key, vel=100, who=(1, 2, 3), beat=0.0):
        """Everybody in unison, or one line for each."""
        texts = [texts] * len(who) if isinstance(texts, str) else texts
        for i, text in zip(who, texts):
            self[f"crowd{i}"].mel(bar, text, lyric=lyric, tr=key, vel=vel, beat=beat)

    def laugh(self, bar, key, tops, beat=2.0, vel=108):
        """あっはっは, as a chord, in eighths"""
        for i, n in enumerate(tops, 1):
            self[f"crowd{i}"].mel(bar, f"{n}:.25 {n}:.25 {n}:.25 {n}:.25 {n}:.5", lyric="あっはっは", tr=key, vel=vel, beat=beat)
