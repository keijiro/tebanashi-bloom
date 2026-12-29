# /// script
# requires-python = ">=3.11"
# dependencies = ["pillow"]
# ///
"""Copy the glyphs the film prints into Assets/Film/Glyphs.txt.

The film then needs neither the font files nor a rasterizer. Run from unity/
after adding a new character to the lyrics or to a string in the code, with
the folder that holds the two fonts (https://hicchicc.github.io/00ff/):

    uv run Tools/typeset.py ~/Downloads
"""
import sys
from pathlib import Path

from PIL import Image, ImageDraw, ImageFont

FILM = Path(__file__).resolve().parents[1] / "Assets/Film"
FONTS = dict(round="x12y12pxMaruMinya.ttf", bold="x10y12pxDonguriDuel.ttf")

# The bold face has no kanji. The title needs this one.
HAND_SET = {("bold", "手"): """
..........
..........
.....####.
.#######..
....##....
.########.
.########.
....##....
##########
##########
....##....
..####....
"""}


def raster(font, c):
    width = round(font.getlength(c))
    image = Image.new("1", (12, 12), 0)
    draw = ImageDraw.Draw(image)
    draw.fontmode = "1"
    draw.text((0, 0), c, 1, font=font)
    return width, [[image.getpixel((x, y)) > 0 for x in range(12)] for y in range(12)]


def main(folder):
    text = (FILM / "Lyrics.txt").read_text()
    text += "".join(p.read_text() for p in FILM.rglob("*.cs"))
    chars = sorted({c for c in text if ord(c) > 0x7f and not c.isspace()} | {chr(i) for i in range(33, 127)})
    lines = []
    for face, name in FONTS.items():
        font = ImageFont.truetype(Path(folder).expanduser() / name, 12)
        for c in chars:
            if (face, c) in HAND_SET:
                rows = HAND_SET[face, c].split()
                width, rows = len(rows[0]), [[x == "#" for x in r.ljust(12, ".")] for r in rows]
            else:
                width, rows = raster(font, c)
            if not any(map(any, rows)):
                if face == "round":
                    print(f"no {face} glyph for {c!r}")
                continue
            bits = "".join(f"{sum(on << 11 - x for x, on in enumerate(r)):03x}" for r in rows)
            lines.append(f"{face} {c} {width} {bits}")
    (FILM / "Glyphs.txt").write_text("\n".join(lines) + "\n")
    print(len(lines), "glyphs")


main(sys.argv[1])
