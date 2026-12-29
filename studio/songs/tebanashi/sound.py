"""Instruments made for this song. Each is an effect that replaces the stem, playing the performed notes of its part.

supersaw   seven detuned saws per note, for the future bass chords
sub        gliding 808 with a pitch drop
wah        additive bass or lead through a moving filter; talk() moves vowels instead
chop       a sampler for sung syllables, retuned by playback speed as on an old MPC
kick, snare, sweep noise, and the radio of the opening bars
"""
import time
from functools import lru_cache

import numpy as np
from scipy import signal
from scipy.ndimage import uniform_filter1d

from studio import voicevox
from studio.mix import chorus, comp, drive, eq, sweep
from studio.render import PRE, SR

TAU = 2 * np.pi


def ease(x):
    x = np.clip(x, 0, 1)
    return x * x * (3 - 2 * x)


def beats(section, n):
    """The beat at every sample of a stem."""
    return np.interp(np.arange(n) / SR - PRE, section._s, section._b)


def put(out, y, at):
    a, b = max(0, at), min(len(out), at + len(y))
    if b > a:
        out[a:b] += y[a - at:b - at]


def layer(body, sample, amount):
    """Set the sample level relative to the new instrument, independent of SoundFont gain."""
    return body + sample * amount * np.sqrt(np.mean(body ** 2) / (np.mean(sample ** 2) + 1e-12))


# ---- polyphonic saws -----------------------------------------------------------------------------------------------------
def polysaw(f, n, phase):
    """Band-limited sawtooth (polyBLEP)."""
    dt = f / SR
    p = (phase + dt * np.arange(n)) % 1.0
    y = 2 * p - 1
    i = p < dt
    u = p[i] / dt
    y[i] -= u + u - u * u - 1
    i = p > 1 - dt
    u = (p[i] - 1) / dt
    y[i] -= u * u + u + u + 1
    return y


def supersaw(x, *, part, detune=0.17, bright=0.7, decay=0.16, dark=1500, trem=(), depth=0.85, seed=3):
    """bright: how much of the open sound comes back after each attack; decay: how fast it closes again.
    trem: [(from beat, to beat, pulses per beat), ...], the wobble of the held chords."""
    rng = np.random.default_rng(seed)
    out, env = np.zeros((len(x), 2)), np.zeros(len(x))
    for a, b, key, v, _ in part.played:
        i, n = round((PRE + a) * SR), int((b - a + 0.05) * SR)
        t = np.arange(n) / SR
        tone = np.zeros((n, 2))
        for k in range(7):
            c = (k - 3) / 3
            y = polysaw(440 * 2 ** ((key - 69 + detune * c * abs(c) ** 0.3) / 12), n, rng.random())
            pan = 0.92 * c * (-1) ** k
            tone += y[:, None] * (1.0 if k == 3 else 0.62) * np.sqrt([(1 - pan) / 2, (1 + pan) / 2])
        g = np.minimum(1, t / 0.003) * np.clip((b - a + 0.05 - t) / 0.05, 0, 1) ** 1.5 * (0.78 + 0.22 * np.exp(-t / 0.10))
        put(out, tone * (g * (v / 100) ** 1.4)[:, None], i)
        e = np.exp(-t / decay) * (v / 100)
        j = max(0, i)
        env[j:j + n] = np.maximum(env[j:j + n], e[:len(env) - j])
    low = eq(out, [("lp", dark), ("lp", dark * 1.3)])
    y = low + (eq(out, [("hs", 7000, 2.5)]) - low) * (bright * (0.22 + 0.78 * env))[:, None]
    if trem:
        b = beats(part.section, len(x))
        for u, w, rate in trem:
            m = (b >= u) & (b < w)
            y[m] *= (1 - depth * (0.5 - 0.5 * np.cos(TAU * rate * (b[m] - u) + np.pi)) ** 1.3)[:, None]
    return y


# ---- monophonic voices ---------------------------------------------------------------------------------------------------
def voice(part, n, glide=0.018, attack=0.003, release=0.02):
    """-> frequency, amplitude, age of the note, velocity and index, sample by sample"""
    key, amp, age, vel, idx = np.zeros(n), np.zeros(n), np.full(n, 9.0), np.full(n, 0.8), np.zeros(n, int)
    ps = part.played
    key[:] = ps[0][2]
    for j, (a, b, k, v, _) in enumerate(ps):
        i = max(0, round((PRE + a) * SR))
        end = min(b, ps[j + 1][0]) if j + 1 < len(ps) else b
        z = min(n, round((PRE + end) * SR))
        key[i:] = k
        t = np.arange(n - i) / SR
        age[i:], vel[i:], idx[i:] = t, v / 100, j
        m = z - i
        if m > 0:
            amp[i:z] = np.minimum(1, t[:m] / attack) * np.minimum(1, (m / SR - t[:m]) / release)
    c = 1 - np.exp(-1 / (glide * SR))
    key = signal.lfilter([c], [1, c - 1], key, zi=[key[0] * (1 - c)])[0]
    return 440 * 2 ** ((key - 69) / 12), amp, age, vel, idx


def sub(x, *, part, decay=0.62, punch=.36, warm=1.65):
    f, amp, age, vel, _ = voice(part, len(x), glide=.013, attack=.009, release=.027)
    phase = TAU * np.cumsum(f * (1 + punch * np.exp(-age / 0.018))) / SR
    y = np.tanh(warm * np.sin(phase) * (0.35 + 0.65 * np.exp(-age / decay))) * amp * vel
    return np.repeat(y[:, None], 2, axis=1)


def additive(part, n, gains, *, harmonics=44, glide=0.018, odd=1.0, release=0.02):
    """Sum of harmonics under a moving filter. gains(frequency, age, velocity, index, beat) works at control rate."""
    f, amp, age, vel, idx = voice(part, n, glide=glide, release=release)
    hop = 48
    c = slice(None, None, hop)
    ctl, grid = np.arange(n)[c], np.arange(n)
    b, phase, y = beats(part.section, n)[c], np.cumsum(f) / SR, np.zeros(n)
    for h in range(1, harmonics + 1):
        fh = h * f[c]
        g = gains(fh, age[c], vel[c], idx[c], b) / h * (fh < 15000) * (odd if h % 2 == 0 else 1)
        if g.max() > 1e-4:
            y += np.interp(grid, ctl, g) * np.sin(TAU * ((h * phase) % 1))
    return y * amp


def resonant(fh, fc, q):
    r = fh / fc
    return 1 / np.sqrt((1 - r * r) ** 2 + (r / q) ** 2) / np.sqrt(1 + r ** 4)


def wah(x, *, part, low=180, high=1900, decay=0.13, q=3.2, wob=(), push=2.4):
    """Filter bass. wob: [(from beat, to beat, pulses per beat), ...] replaces the envelope by an LFO there."""
    def gains(fh, age, vel, idx, b):
        e = np.exp(-age / decay) * vel
        for u, w, rate in wob:
            m = (b >= u) & (b < w)
            e = np.where(m, 0.5 - 0.5 * np.cos(TAU * rate * (b - u)), e)
        return resonant(fh, low * (high / low) ** np.clip(e, 0, 1.1), q)
    y = np.tanh(push * additive(part, len(x), gains))
    return np.repeat(y[:, None], 2, axis=1)


VOWELS = dict(a=(800, 1300, 2700), i=(320, 2350, 3000), u=(360, 900, 2500), e=(520, 1950, 2700), o=(480, 850, 2600))


def talk(x, *, part, words=("ao", "ia", "ua", "ai"), glide=0.035):
    """A lead that opens its mouth: every note glides between two vowels, like a talk box."""
    paths = np.log(np.array([[VOWELS[w[0]], VOWELS[w[1]]] for w in words], float))

    def gains(fh, age, vel, idx, b):
        w = paths[idx % len(words)]
        k = ease((age - 0.02) / 0.16)[:, None]
        fm = np.exp(w[:, 0] * (1 - k) + w[:, 1] * k)
        g = 0.05
        for j, (width, level) in enumerate(((0.16, 1), (0.13, 0.9), (0.11, 0.55))):
            g = g + level * np.exp(-0.5 * (np.log(fh / fm[:, j]) / width) ** 2)
        return g * np.sqrt(np.maximum(fh, 100) / 400) * 1.6
    y = np.tanh(1.8 * additive(part, len(x), gains, harmonics=36, glide=glide, odd=0.8))
    return chorus(np.repeat(y[:, None], 2, axis=1), 0.3)


# ---- voice chops ---------------------------------------------------------------------------------------------------------
@lru_cache
def syllable(mora, base, singer, dur=0.62):
    """One sung syllable, trimmed to its attack and levelled."""
    from .vocal import delivery
    start, flat = 0.4, delivery(keep=0.0, vib=0.0, scoop=0.0, snap=0.0)
    for retry in range(6):
        try:            # two sections may write the same phrase into the cache at the same moment
            y = voicevox.sing([(start, start + dur, base, mora, 100)], int(1.5 * SR), singer, flat)[:, 0]
            break
        except FileNotFoundError:
            time.sleep(0.3 + retry)
    lead = 0.045 if mora in "ぱたか" else 0.012
    y = y[int((start - lead) * SR):int((start + dur) * SR)]
    y = eq(y[:, None], [("hp", 180)])[:, 0]
    fade = np.minimum(1, np.arange(len(y)) / 60) * np.minimum(1, np.arange(len(y))[::-1] / 900)
    return y * fade / (np.sqrt(np.mean(y ** 2)) + 1e-9) * 0.1


def chop(x, *, part, words="ぱややぱぱやあや", base=67, singer="雨晴はう", tail=0.03):
    out = np.zeros(len(x))
    for j, (a, b, key, v, _) in enumerate(part.played):
        s = syllable(words[j % len(words)], base, singer)
        n = int((b - a + tail) * SR)
        y = np.interp(np.arange(n) * 2 ** ((key - base) / 12), np.arange(len(s)), s, right=0)
        put(out, y * np.clip((n - np.arange(n)) / (tail * SR), 0, 1) * (v / 100) ** 1.2, round((PRE + a) * SR))
    y = drive(eq(np.repeat(out[:, None], 2, axis=1), [("hp", 320), ("pk", 1400, -2, 1), ("hs", 6000, 3)]), 5)
    return chorus(y, 0.34, rate=0.7, depth=0.0016)


# ---- drums and noise -----------------------------------------------------------------------------------------------------
def kick(x, *, part, sample=.42, length=.068):
    """A short pitched thump, with only the beater coming from the kit."""
    out = np.zeros(len(x))
    t = np.arange(int(0.42 * SR)) / SR
    phase = TAU * (53 * t + 1.42 * (1 - np.exp(-t / .021)) + .75 * (1 - np.exp(-t / .0018)))
    body = np.tanh(1.85 * np.sin(phase) * np.exp(-(t / length) ** 1.55)) * ease(t / .0004)
    body *= 1 + .42 * np.exp(-t / .023)
    for a, _, _, v, _ in part.played:
        put(out, body * (v / 110) ** 1.4, round((PRE + a) * SR))
    attack = eq(x, [("hp", 420), ("pk", 3400, 4, .8), ("lp", 10000)])
    return np.tanh(layer(out[:, None], attack, sample))


def snare(x, *, part, sample=.48, size=.056):
    """Wide noise and a short pitched skin, layered with the sampled snare."""
    rng = np.random.default_rng(12)
    out = np.zeros((len(x), 2))
    t = np.arange(int(0.6 * SR)) / SR
    for a, _, _, v, _ in part.played:
        u = v / 110
        skin = np.sin(TAU * (203 * t + .94 * (1 - np.exp(-t / .010)))) * np.exp(-t / .046)
        noise = eq(rng.normal(size=(len(t), 2)), [("hp", 1200), ("lp", 11200)])
        flam = sum(np.exp(-np.maximum(t - d, 0) / 0.007) * (t >= d) for d in (0, 0.011, 0.021)) * 0.4
        wires = noise * (.48 * u * (np.exp(-t / size) + flam))[:, None]
        put(out, (skin[:, None] + wires) * u ** 1.4 * ease(t / .0004)[:, None], round((PRE + a) * SR))
    return np.tanh(1.2 * layer(out, x, sample))


def hands(x, *, part):
    """A group around the central clap. Each pair of hands has a different timing and resonant cavity."""
    rng = np.random.default_rng(72)
    out = np.zeros_like(x)
    t = np.arange(round(.23 * SR)) / SR
    for a, _, _, v, _ in part.played:
        for lag, pan in ((-.011, -.8), (.001, .18), (.009, .83), (.021, -.42)):
            cavity = rng.uniform(850, 1450)
            y = eq(rng.standard_normal(len(t)), [("hp", 520), ("pk", cavity, 7, 1.5), ("lp", 8400)])
            env = ease(t / .0005) * (.8 * np.exp(-t / .009) + .21 * np.exp(-t / .046))
            offset = round((PRE + a + lag + rng.normal(0, .003)) * SR)
            put(out, (y * env * v / 100)[:, None] * np.sqrt([1 - pan, 1 + pan]), offset)
    return np.tanh(layer(out, x, .66))


def hats(x, *, part):
    """Keep the metal attack, vary the air on each stroke and choke open notes at the next hit."""
    rng = np.random.default_rng(21)
    out = np.zeros_like(x)
    for i, (a, _, key, v, _) in enumerate(part.played):
        gap = part.played[i + 1][0] - a if i + 1 < len(part.played) else .4
        dur = min(.35, max(.02, gap + .008))
        t = np.arange(round(dur * SR)) / SR
        decay = (.097 if key == 46 else .025) * rng.uniform(.76, 1.2)
        y = eq(rng.normal(size=len(t)), [("hp", 6800), ("lp", 14500)])
        y *= ease(t / .0015) * ease((dur - t) / .009) * np.exp(-t / decay) * (v / 100) ** 1.8
        pan = rng.uniform(-.4, .4)
        put(out, y[:, None] * np.sqrt([1 - pan, 1 + pan]), round((PRE + a) * SR))
    return layer(out, x, .78)


def riser(x, *, part, down=False):
    """Every note is one sweep of noise with a tone in it: up into the downbeat, or down out of it."""
    rng = np.random.default_rng(8)
    out = np.zeros((len(x), 2))
    for a, b, key, v, _ in part.played:
        i, n = round((PRE + a) * SR), int((b - a) * SR)
        u = np.arange(n) / n
        w = 1 - u if down else u
        noise = rng.normal(size=(n, 2)) * 0.3
        f = 440 * 2 ** ((key - 69 + 24 * w) / 12)
        tone = signal.sawtooth(TAU * np.cumsum(f) / SR) * 0.10 * (0.6 + 0.4 * np.sin(TAU * np.cumsum(4 + 14 * w) / SR))
        y = (noise + tone[:, None]) * (w ** (2.6 if down else 1.7) * np.minimum(1, (n - np.arange(n)) / 400))[:, None]
        ts = np.linspace(0, n / SR, 12)
        fc = 350 * (11000 / 350) ** np.interp(ts, np.arange(n) / SR, w)
        put(out, sweep(y, list(zip(ts, fc)), res=1.2) * v / 100, i)
    return out


def loop(x):
    """The breakbeat as an old sampler would keep it: squashed, narrow, without the top octave."""
    y = comp(x / (np.abs(x).max() + 1e-9), -22, 5, 0.004, 0.07)
    y = eq(drive(y, 9), [("hp", 110), ("pk", 240, 2, 1), ("lp", 9000)])
    return np.round(y * 512) / 512


def radio(section, until):
    """The first bars come out of a small radio; the room opens at the given beat."""
    def f(x):
        n, t = len(x), np.arange(len(x)) / SR
        rng = np.random.default_rng(77)
        wow = 0.004 + 0.0007 * np.sin(TAU * 0.55 * t) + 0.00012 * np.sin(TAU * 6.3 * t)
        m = np.interp(t - wow, t, x.mean(axis=1), left=0)
        m = eq(m[:, None], [("hp", 330), ("hp", 330), ("pk", 1500, 4, 0.8), ("lp", 3600), ("lp", 3600)])
        m = drive(m, 8)
        ref = np.sqrt(np.mean(m[:int(6 * SR)] ** 2))
        dust = np.zeros(n)
        dust[rng.integers(0, n, int(n / SR * 9))] = rng.exponential(1, int(n / SR * 9))
        dust = eq(dust[:, None], [("hp", 900), ("lp", 5000)]) * 22 + eq(rng.normal(size=(n, 1)), [("hp", 500), ("lp", 4000)]) * 0.05
        k = ease((beats(section, n) - until + 0.06) / 0.06)[:, None]
        return (m * .67 + dust * ref * .36) * (1 - k) + x * k
    return f


def pocket(x, rev, *, part, depth, chords):
    """Open space before the kick and recover over an eighth note. Leave the sides of the chords open under the lead."""
    s = part.section
    kick = next((p for p in s.parts if p.name == "kick"), None)
    if kick and depth:
        # Ease into each dip to avoid a step in a sustained bass waveform.
        ahead = round(.074 * SR)
        t = np.arange(-ahead, round(.5 * 60 / s.bpm(0) * SR)) / SR
        shape = ease((t + .074) / .070) * (1 - ease((t - .021) / .21))
        env = np.zeros(len(x))
        for hit, _, _, velocity, _ in kick.played:
            a = round((hit + PRE) * SR) - ahead
            window = env[a:a + len(shape)]
            np.maximum(window, shape[:len(window)] * min(1, velocity / 95), out=window)
        x *= (1 - depth * env)[:, None]
    lead = next((p for p in s.parts if p.name == "vocal"), None)
    if lead and chords:
        gate = np.zeros(len(x))
        for note in lead.notes:
            a = round((PRE + s.time(s.warp(note.t)) - .04) * SR)
            b = round((PRE + s.time(s.warp(note.t + note.d)) + .055) * SR)
            gate[a:b] = 1
        gate = uniform_filter1d(gate, int(.13 * SR))
        mid = signal.sosfiltfilt(signal.butter(2, [630, 3900], "bandpass", fs=SR, output="sos"), x.mean(axis=1))
        x -= (.25 * gate * mid)[:, None]
    return x * rev


def glue(x):
    """Section bus. The engine still adds its own high shelf and limiter afterwards."""
    x = eq(x, [("hp", 23), ("ls", 83, -.65), ("pk", 350, -1.7, .8), ("pk", 2900, .55, 1.1), ("hs", 7500, .95)])
    x = comp(x / (np.abs(x).max() + 1e-9), -13, 1.7, .032, .078)
    return x * .38 + drive(x, 3.4) * .62
