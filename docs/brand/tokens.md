# Brand and design tokens

Lanternshelf's look comes from the [mockup](https://claude.ai/artifact/HBtu4vFVHiJkF8Axyn633H). These values were read from its source on 2026-12-02. When the app is built, they become its Avalonia resources. Change them there and here together.

## Logo

- `mark.svg` and `mark-dark.svg`: the lantern, drawn in 1.5 px strokes on a 24 × 24 grid, with the flame filled in the accent. The paths are the mockup's own.
- `lockup.svg` and `lockup-dark.svg`: the mark beside the wordmark in bold Literata, outlined to paths because GitHub can't load web fonts inside an SVG. `scripts/make_lockup.py` rebuilds them from the marks; rerun it whenever a mark changes.
- `app-icon.svg`: the dark mark on a midnight tile, with a heavier stroke so it reads at 16 px in the tray. `scripts/make_icons.py` builds `app-icon.png` and `app-icon.ico` from it.
- In the app the flame takes the chosen accent. It breathes while syncing (scale .86 to 1.06, opacity .75 to 1, over 3.2 s) and is an outline when paused.

| | Light | Dark |
|---|---|---|
| Lantern | `#1A202B` | `#F4EDE0` |
| Flame | `#D9A65A` | `#E9B86E` |

## Type

| Role | Family | Fallbacks |
|---|---|---|
| Interface | Geist | Segoe UI Variable, Segoe UI |
| Reading and titles | Literata | Source Serif 4, Georgia |

Avalonia reads neither WOFF2 nor variable fonts, so the fonts ship as static TTF files.

## Color: the midnight theme

| Token | Value |
|---|---|
| Window and sidebar | `#10131B` |
| Content | `#1A202B` |
| Elevated | `#252C39` |
| Inset | `#12161F` |
| Toolbar | `#141822` |
| Dialog | `#222936` |
| Control, hover, pressed | `#2A3140`, `#323A4B`, `#232936` |
| Input | `#0E1118` |
| Text: primary, secondary, tertiary, disabled | `#F4EDE0`, `#B6B0A6`, `#8E8C89`, `#5A5F6B` |
| Text on accent | `#1A1408` |
| Success, and its text | `#96A99C`, `#B4C4B9` |
| Danger, and its text | `#C78C9C`, `#DDA9B6` |

Accents, as base, hover and pressed:

| Accent | Base | Hover | Pressed |
|---|---|---|---|
| Gold (default) | `#E9B86E` | `#F0C684` | `#D9A65A` |
| Rose | `#D49AAA` | `#DFACBA` | `#C48A9A` |
| Sage | `#A3B8AA` | `#B3C6BA` | `#91A698` |

Selection is the accent at 13%, the soft accent 15%, and the focus ring 2 px of the accent at 60%.

## Motion

| Token | Time | Used for |
|---|---|---|
| Micro | 140 ms | small changes |
| Nav | 220 ms | navigation |
| Panel | 300 ms | panels |
| Immersive | 420 ms | immersive moments |
| Success | 600 ms | the saved pulse |

- Ease: `cubic-bezier(.22,1,.36,1)`. Spring: `cubic-bezier(.3,1.12,.5,1)`.
- Every time is 0 when Reduce motion is on, in Settings or in Windows.
- Looping animations stop while the window is hidden.

## Density

Rows have 15 px of padding above and below and a 7 px gap, or 9 px and 4 px when compact.
