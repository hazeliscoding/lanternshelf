# Bundled fonts

Avalonia reads neither WOFF2 nor variable fonts, so the fonts here are static TTF files.

## Literata

Regular (400) and Bold (700) at the 12 pt optical size, cut from `Literata[opsz,wght].ttf` in
<https://github.com/google/fonts/tree/main/ofl/literata> on 2026-12-02 with fontTools' instancer, and named plain "Literata"
so both weights share one family. SIL Open Font License 1.1; see `Literata/OFL.txt`.

To rebuild, run in the folder that holds the variable font:

```
uv run --no-project --with fonttools python -I - <<'PY'
from fontTools.ttLib import TTFont
from fontTools.varLib import instancer

for style, weight in (("Regular", 400), ("Bold", 700)):
    font = instancer.instantiateVariableFont(TTFont("Literata[opsz,wght].ttf"), {"wght": weight, "opsz": 12})
    name = font["name"]
    name.names = [r for r in name.names if r.nameID not in (16, 17, 25)]
    for id, value in ((1, "Literata"), (2, style), (4, f"Literata {style}"), (6, f"Literata-{style}")):
        name.setName(value, id, 3, 1, 0x409)
    font["OS/2"].usWeightClass = weight
    font["OS/2"].fsSelection = (font["OS/2"].fsSelection & ~0x61) | (0x20 if weight == 700 else 0x40)
    font["head"].macStyle = 1 if weight == 700 else 0
    if "STAT" in font:
        del font["STAT"]
    font.save(f"Literata-{style}.ttf")
PY
```

## Geist

Not bundled yet. The interface falls back to Segoe UI Variable until it is.
