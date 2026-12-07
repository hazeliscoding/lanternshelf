<h1 align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/brand/lockup-dark.svg">
    <img alt="Lanternshelf" src="docs/brand/lockup.svg" height="56">
  </picture>
</h1>

**An archive of your own.** Lanternshelf is a free Windows app that turns the AO3 fics you download into a library of your own, on your own PC.

From 29 October to 15 November 2026, AO3 was down. Fics open in browser tabs were gone on the next refresh, and nobody knew when they'd be back. AO3's own Download button saves a fic, but leaves you with a Downloads folder full of files. Lanternshelf sits in the tray, picks up each fic you download, and keeps it in a library you can search and read, as a plain file that opens with or without it.

> **Status: planning.** Nothing to download yet. [ROADMAP.md](ROADMAP.md) says what gets built, in what order. The [design mockup](https://claude.ai/artifact/HBtu4vFVHiJkF8Axyn633H) shows where it's heading.

## Before and after

| When… | Today | With Lanternshelf |
|---|---|---|
| AO3 goes down | the fic in your tab is gone on refresh | the fics you saved are on your PC, and open where you stopped |
| a WIP updates | you download it again, and now have two files | download it again: the fuller one becomes your copy, and the old one is kept as a version |
| an author deletes or locks a work | it's gone | your copy stays |
| you want that one fic again | dig through your Downloads folder | search your library by AO3's own tags |

## What it does

- **Takes in what you download.** Click Download on AO3 and choose HTML. Lanternshelf picks the file up and shelves it. You can also drag a file in.
- **Keeps whole works,** with their tags, summary and notes. Download a work again to update it, and the earlier version is kept.
- **A library laid out like AO3.** Filter by fandom, relationship, character, tags, rating, and complete or WIP. Sort by last read.
- **A reader in the app,** with your choice of theme, font, size and width. It remembers your place.

You keep reading on AO3 in your browser. Lanternshelf changes nothing about that.

## The promise

- **Your copies outlive everything.** Each work is a plain HTML file in a normal folder. It opens in any browser, without Lanternshelf. An update never replaces a saved work with less.
- **Asks AO3 for nothing.** Lanternshelf never contacts AO3 and never signs in. You download in your own browser, so it adds no load to a site that runs on volunteers and donations, and your account is never at risk.
- **Light.** A tray app that starts fast and uses little memory.

## What it will never do

- **Host, share or sell** anyone's work. Your copies are for you. The fic belongs to its author.
- **Feed anything to AI.**
- **Ask for your AO3 password.** It never signs in.

Lanternshelf is a fan project. It isn't affiliated with or endorsed by AO3 or the Organization for Transformative Works.

## Alternatives

Checked against each tool's own pages on 2026-11-16, before AO3 began refusing many tools that fetch for themselves. Lanternshelf's row is the plan, not a release.

| | Saves on its own | Where copies live | Updates WIPs | Runs as |
|---|---|---|---|---|
| **Lanternshelf** (planned) | no, you click Download on AO3 and it shelves the file | your PC, as HTML files | when you download again, keeping the old version | a Windows tray app |
| AO3's Download button | no, one work at a time | your PC | no | AO3 itself |
| [FanFicFare](https://github.com/JimmXinu/FanFicFare) 4.63.0 | no, you say what to get | your PC | yes, when asked | a Calibre plugin or the command line |
| [WebToEpub](https://addons.mozilla.org/addon/webtoepub-for-baka-tsuki/) | no, one click per work | your PC, as EPUB | no | a browser extension |
| [AO3 Saver](https://addons.mozilla.org/addon/ao3-saver/) | yes, each work you open | its developer's server | only the chapter you're on, unless you open the full work | a browser extension |

**Pick FanFicFare** if you use Calibre, want EPUBs for an e-reader, or read on sites other than AO3. **Pick WebToEpub** to save the odd fic without installing an app. **AO3's Download button alone is enough** if a folder of files suits you. **Pick AO3 Saver** if you want your saved works reachable from any computer and don't mind where they're stored.

## Contributing

Issues are welcome. Open work and decisions are in [ROADMAP.md](ROADMAP.md).

## License

[Apache-2.0](LICENSE). The wordmark uses [Literata](https://github.com/google/fonts/tree/main/ofl/literata), under the SIL Open Font License 1.1.
