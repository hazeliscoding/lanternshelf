"""Builds docs/brand/lockup.svg and lockup-dark.svg: the lantern beside "Lanternshelf" in outlined Literata.

GitHub can't load web fonts inside an SVG, so the wordmark is converted to paths.
Rerun this whenever mark.svg or mark-dark.svg changes.

Usage:
  uv run --no-project --with fonttools --with uharfbuzz python -I scripts/make_lockup.py "<Literata[opsz,wght].ttf>" docs/brand

Literata is under the SIL Open Font License 1.1:
  https://github.com/google/fonts/tree/main/ofl/literata
"""

import re
import sys
import tempfile
from pathlib import Path

import uharfbuzz as hb
from fontTools.pens.svgPathPen import SVGPathPen
from fontTools.pens.transformPen import TransformPen
from fontTools.ttLib import TTFont
from fontTools.varLib import instancer

WORD = "Lanternshelf"
AXES = {"wght": 700, "opsz": 36}  # the bold display cut of the variable font
INK = {"": "#1A202B", "-dark": "#F4EDE0"}  # the lantern's own colors, from tokens.md
MARK = 64  # the lockup's height; the mark's 24 x 24 grid is scaled up to it
BASELINE = 42  # centres the word's capitals on the lantern's glass
CAP_HEIGHT = 24
GAP = 2


def num(v: float) -> str:
    return f"{v:.2f}".rstrip("0").rstrip(".")


def wordmark(font_path: str) -> tuple[str, float]:
    font = TTFont(font_path)
    if "fvar" in font:
        font = instancer.instantiateVariableFont(font, AXES)
        static = Path(tempfile.mkdtemp()) / "static.ttf"
        font.save(static)
        font_path = str(static)
    scale = CAP_HEIGHT / font["OS/2"].sCapHeight
    glyphs = font.getGlyphSet()
    order = font.getGlyphOrder()

    buf = hb.Buffer()
    buf.add_str(WORD)
    buf.guess_segment_properties()
    hb.shape(hb.Font(hb.Face(hb.Blob.from_file_path(font_path))), buf)  # applies the font's kerning

    pen = SVGPathPen(glyphs, ntos=num)
    x = 0
    for info, pos in zip(buf.glyph_infos, buf.glyph_positions):
        # Font units point up; SVG points down. Origin is the baseline at the word's left edge.
        offset = ((x + pos.x_offset) * scale, -pos.y_offset * scale)
        glyphs[order[info.codepoint]].draw(TransformPen(pen, (scale, 0, 0, -scale, *offset)))
        x += pos.x_advance
    return pen.getCommands(), x * scale


def mark_group(path: Path) -> str:
    svg = path.read_text(encoding="utf-8")
    root, body = re.search(r"<svg([^>]*)>(.*)</svg>", svg, re.S).groups()
    stroke = " ".join(re.findall(r'stroke(?:-\w+)?="[^"]*"', root))  # the strokes live on the mark's root
    body = re.sub(r"<title>.*?</title>", "", body).strip()
    return f'<g transform="scale({num(MARK / 24)})" {stroke}>{body}</g>'


def main() -> None:
    if len(sys.argv) != 3:
        sys.exit(__doc__)
    font_path, out = sys.argv[1], Path(sys.argv[2])
    word, word_width = wordmark(font_path)
    width = MARK + GAP + word_width + 6  # the f overhangs its advance
    for suffix, ink in INK.items():
        svg = (
            f'<svg xmlns="http://www.w3.org/2000/svg" width="{num(width)}" height="{MARK}" '
            f'viewBox="0 0 {num(width)} {MARK}" fill="none" role="img" aria-label="Lanternshelf">'
            f"<title>Lanternshelf</title>"
            f"{mark_group(out / f'mark{suffix}.svg')}"
            f'<path transform="translate({MARK + GAP} {BASELINE})" d="{word}" fill="{ink}"/>'
            f"</svg>\n"
        )
        (out / f"lockup{suffix}.svg").write_text(svg, encoding="utf-8", newline="\n")
        print(f"wrote {out / f'lockup{suffix}.svg'} ({num(width)} x {MARK})")


if __name__ == "__main__":
    main()
