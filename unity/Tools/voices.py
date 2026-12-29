"""Write the lip-sync cues of every singer to Assets/Film/Voices.txt.

The score knows when each mora is sung, so the mouths follow it directly
instead of an analysis of the mix. Run from unity/ whenever the tune moves:

    ../studio/.venv/bin/python Tools/voices.py
"""
import importlib
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
STUDIO = ROOT.parent / "studio"
sys.path.insert(0, str(STUDIO))
sys.dont_write_bytecode = True

from songs.tebanashi import song  # noqa: E402

LEAD_IN = 0.6       # silence before the first bar in the rendered master
SINGERS = dict(vocal="a", crowd1="b", crowd2="c", crowd3="d")       # the apprentice who sings each part
ROWS = dict(a="あかさたなはまやらわがざだばぱぁゃ", i="いきしちにひみりぎじぢびぴぃ", u="うくすつぬふむゆるぐずづぶぷぅゅ",
            e="えけせてねへめれげぜでべぺぇ", o="おこそとのほもよろをごぞどぼぽぉょ", n="ん", x="っ")
VOWEL = {kana: vowel for vowel, row in ROWS.items() for kana in row}


def main():
    cues, start = {who: [] for who in SINGERS.values()}, LEAD_IN
    for name in song.SECTIONS:
        section = importlib.import_module(f"songs.tebanashi.{name}").make()
        for part in section.parts:
            if part.name in SINGERS:
                for n in part.notes:
                    on, off = (start + section.time(section.warp(b)) for b in (n.t, n.t + 0.92 * n.d))
                    cues[SINGERS[part.name]].append((on, off, VOWEL[n.lyric[-1]]))
        start += section.seconds
    lines = []
    for who, notes in cues.items():
        words, notes = [], sorted(notes)
        for (on, off, vowel), after in zip(notes, notes[1:] + [(1e9, 0, "")]):
            words.append(f"{on:.3f}{vowel}")
            if after[0] - off > 0.06:
                words.append(f"{off:.3f}-")
        lines.append(" ".join([who, *words]))
    (ROOT / "Assets/Film/Voices.txt").write_text("\n".join(lines) + "\n")


main()
