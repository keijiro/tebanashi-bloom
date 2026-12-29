"""The singers: timing of consonants, pitch and loudness of every phrase before synthesis, and the lead's own effects.

Adapted from the tuning of 月曳き, for shorter and dryer notes: this voice is a part of the rhythm section."""
from functools import partial

import numpy as np
from scipy import signal
from scipy.ndimage import gaussian_filter1d, uniform_filter1d

from studio.mix import db, drive, eq, reverb, shimmer, throw
from studio.render import PRE, SR
from studio.voicevox import FPS

from . import material as m
from .sound import ease

TAKE = "bloom-2"        # featured takes. Keep the other singers and the sampler on their original takes.
SOUNDS = ("a", "i", "u", "e", "o", "A", "I", "U", "E", "O", "N", "cl")
# frames (1/93.75 s): a sixteenth note is eleven of them, so a consonant may not take more than half of it
LONGEST = dict(s=6, sh=6, ts=6, ch=6, h=5, hy=6, f=5, k=5, ky=6, t=5, p=5, z=5, j=5, m=5, n=5, r=4, g=5, d=5, b=5, w=5, y=5)


# Relative accents in dB, one per mora. The two halves of the title have different attacks.
ACCENTS = {
    m.HOOK_L: (1.8, -1.5, .8, -2, 1.7, 1.2, -.6, -2.2),
    "はながさくう": (-1, 1, -1.4, 1, 1.5, -1),
    "ほおきがかってにとんでった": (1, -1.5, .8, -1, 1.4, 0, .6, -2, 1.8, -1, .4, 0, .8),
    "ためいきもくもく": (.6, 0, -1, -2, 1.7, -1.2, 1, -2),
    "いじいじ": (1, -2, 1.8, -1.4),
    "さんにいいち": (.8, -2, 1.3, -1.5, 2, -.5),
    "あらら": (1.8, -.8, 1.1),
    "おさきに": (-1, 1.4, .2, -1.8),
    "しつれえ": (.8, -1.2, 1.6, -1.2),
}


def expression(words, i, t, left, last, jump, double):
    """Pitch in semitones, level in dB. Short notes bounce, long notes open up after the attack."""
    stress = ACCENTS.get(words)
    gain = stress[i] if stress else .7 * np.cos(i * 2.35)
    bend = -np.clip(jump * .22, -.65, .95) * (1 - ease(t / .055))
    if words == m.HOOK_L:
        if i in (0, 4):
            bend -= (.5 if i == 0 else 1.35) * (1 - ease(t / .085))
        if i == 2:
            bend += .48 * np.exp(-((t - .065) / .038) ** 2)
        if i == 3:  # cut し before the next downstroke
            gain -= 5 * (1 - ease(left / .04))
        if i == 5:
            bend += .32 * np.sin(np.pi * ease(t / .18))
    elif words == "さんにいいち":
        bend -= (.35 + .15 * i) * (1 - ease(t / .07))
        gain -= 3 * (1 - ease(left / .065))
    elif last and words in ("あらら", "こわい", "おちる", "はねちゃお", "しつれえ"):
        bend += 1.65 * (1 - ease(left / .105))
    elif last and words.endswith(("しょんぼり", "だけ", "もくもく", "いじいじ", "がらあき")):
        bend -= 1.35 * (1 - ease(left / .095))
    if len(t) > .32 * FPS:
        gain += 2.2 * ease((t - .09) / .28) - 1.8 * (1 - ease(left / .17))
        bend -= .45 * (1 - ease(t / .105))
    if double:
        bend = .55 * bend + .10 * np.sin(3.9 * i + 13 * t)
    return bend, gain


def tune(q, score, *, keep, vib, rate, scoop, level, snap, role=None):
    """snap: 0 = the notes are held to their end, 1 = every vowel falls away quickly like a plucked string"""
    for a, b in zip(q.phonemes, q.phonemes[1:]):
        spare = b.frame_length - LONGEST.get(b.phoneme, b.frame_length)
        if a.phoneme in SOUNDS and a.phoneme != "cl" and spare > 0:
            a.frame_length += spare
            b.frame_length -= spare
    slots, end = [], 0
    for ph in q.phonemes:
        start, end = end, end + ph.frame_length
        if ph.phoneme in SOUNDS:
            slots.append((start, end, ph.phoneme))
    keys = [p for _, _, p in score if p is not None]
    words = "".join(mora for _, mora, _ in score)
    raw = 69 + 12 * np.log2(np.maximum(q.f0, 1) / 440)
    volume = np.maximum(q.volume, 0)
    pitch, bend, voiced = np.full(len(raw), float(keys[0])), np.zeros(len(raw)), np.array(q.f0) > 0

    # An opening consonant of two or three frames is lost behind the drums: borrow time from the rest before it.
    pause, onset = q.phonemes[:2]
    if pause.phoneme == "pau" and onset.phoneme in ("k", "t", "f", "h", "s", "sh", "ts", "p", "ch"):
        want = 6 if onset.phoneme in ("k", "t", "p") else 8
        if onset.frame_length < want < pause.frame_length:
            a = slots[0][0]
            pause.frame_length -= want - onset.frame_length
            onset.frame_length = want
            volume[a - want:a] = np.maximum(volume[a - want:a], np.linspace(0.02, 0.10, want))

    for i, ((a, b, sound), key) in enumerate(zip(slots, keys, strict=True)):
        before = slots[i - 1][1] if i else 0
        fresh = a - before >= 15
        last = i == len(slots) - 1 or slots[i + 1][0] - b >= 15
        pitch[(before + a) // 2 + 1:] = key
        t = (np.arange(b - a) + 0.5) / FPS
        left = (b - a) / FPS - t
        if fresh:
            bend[a:b] -= scoop * (1 - ease(t / 0.07))
        elif key - keys[i - 1] >= 3:
            bend[a:b] += 0.22 * np.exp(-((t - 0.06) / 0.04) ** 2)
        phase = rate * t + 0.10 * t ** 2
        depth = ease((t - .15) / .24) if role else ease((t - .32) / .4)
        bend[a:b] += vib * np.sin(2 * np.pi * phase) * depth * ease(left / 0.12)
        if last:
            bend[a:b] -= 0.5 * (1 - ease(left / 0.10))
        if sound == "cl":
            continue
        voiced[a:b] = True
        body = volume[a:b]
        target = 0.17 * (max(np.median(body), 0.03) / 0.17) ** 0.3 * level
        hold = ease(t / 0.03) * ease(left / (0.07 if last else 0.03))
        body += hold * (target - body) * 0.88
        body *= 1.10 - snap * 0.38 * ease(t / 0.16)
        if last:
            body *= 0.3 + 0.7 * ease(left / 0.09)
        if role:
            jump = 0 if fresh else key - keys[i - 1]
            glide, accent = expression(words, i, t, left, last, jump, role == "double")
            bend[a:b] += glide
            body *= db(accent)

    pitch = gaussian_filter1d(pitch, 0.016 * FPS)
    detail = gaussian_filter1d(np.clip(raw - pitch, -1, 1), 1.5)
    pitch += gaussian_filter1d(bend, 1) + keep * detail
    q.f0 = np.where(voiced, 440 * 2 ** ((pitch - 69) / 12), 0).tolist()
    q.volume = volume.tolist()


def delivery(**kw):
    """-> the (version, edit) pair for mix["tune"]"""
    kw = dict(keep=0.28, vib=0.16, rate=5.5, scoop=0.6, level=1.0, snap=0.5) | kw
    version = TAKE if kw.get("role") else "bloom-1"
    return version + repr(sorted(kw.items())), partial(tune, **kw)


def spread(x):
    """Two short, slowly moving delays: a wide double from one take."""
    t = np.arange(len(x)) / SR
    y = np.empty_like(x)
    for c, (d, r) in enumerate(((0.012, 0.31), (0.019, 0.43))):
        y[:, c] = np.interp(t - d - 0.0011 * np.sin(2 * np.pi * r * t + c * 2), t, x[:, 0], left=0)
    return y


def tame(x):
    """Pull back 2.2-4.5 kHz and the esses, only while they dominate."""
    dry = x[:, 0]
    band = signal.sosfiltfilt(signal.butter(2, [2200, 4500], "bandpass", fs=SR, output="sos"), dry)
    air = signal.sosfiltfilt(signal.butter(2, 5700, "highpass", fs=SR, output="sos"), dry)
    n = int(0.05 * SR)
    whole = uniform_filter1d(dry ** 2, n)
    excess = np.clip((uniform_filter1d(band ** 2, n) - 0.12 * whole) / (whole + 1e-4), 0, 0.3)
    hiss = np.clip((uniform_filter1d(air ** 2, n // 2) - 0.2 * whole) / (whole + 1e-4), 0, 0.35)
    y = dry - band * uniform_filter1d(1.2 * excess, n) - air * hiss
    return np.repeat(y[:, None], 2, axis=1)


def inhale(x, at, duration):
    """Pull the first vowel of the hook backwards into the space leading up to it."""
    end = round((at + PRE) * SR)
    n = round(duration * SR)
    src = x[end:end + round(.23 * SR)]
    tail = reverb(eq(src[::-1], [("hp", 650), ("lp", 6500)]), "plate")
    reverse = tail[len(src):len(src) + n][::-1]
    t = np.arange(n) / SR
    env = ease(t / duration) * ease((duration - t) / .055)
    x[end - n:end] += .48 * reverse * env[:, None]


def lead_fx(section, part, wet=0.42, gap=0.95):
    """Close and dry in the centre, a thin double at the sides, and an echo of the last syllable thrown into the holes."""
    def f(x):
        x = tame(x)
        x = 0.72 * x + 0.28 * drive(x, 5)
        wide = section.name in ("chorus1", "chorus2", "final", "finale")
        x = x + (.21 if wide else .10) * eq(spread(x), [("hp", 500), ("lp", 7500)])
        notes, spans = sorted(part.notes, key=lambda n: n.t), []
        for i, note in enumerate(notes):
            end = note.t + note.d
            # Leave the two handclaps, the count-in stop and the final goodbye exposed.
            if note.lyric in ("む", "っ") or (section.name == "finale" and end >= 40):
                continue
            if section.name in ("pre1", "pre2") and note.lyric == "ち":
                continue
            if i + 1 == len(notes) or notes[i + 1].t - end >= gap:
                e = section.time(section.warp(end)) + PRE
                spans.append((e - min(.26, note.d * 60 / section.bpm(0)), e + .02))
        if wide and section.name != "finale":
            # Let only はながさくう trail into the drop, one octave up.
            start = round((section.time(56) + PRE) * SR)
            x[start:] = shimmer(x[start:], .23, "plate")[:len(x) - start]
        if section.name == "chorus2":
            inhale(x, section.time(32), .36)
        if section.name == "final":
            inhale(x, 0, .23)
        return throw(x, spans, .75 * 60 / section.bpm(0), .37, wet, tone=(500, 4700), tuck=.9)
    return f
