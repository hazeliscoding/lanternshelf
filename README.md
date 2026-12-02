<h1 align="center">
  <picture>
    <source media="(prefers-color-scheme: dark)" srcset="docs/brand/lockup-dark.svg">
    <img alt="Lanternshelf" src="docs/brand/lockup.svg" height="56">
  </picture>
</h1>

**An archive of your own.** Lanternshelf is a free Windows app that keeps your own copy of every AO3 fic you read, on your own PC.

From 29 October to 15 November 2026, AO3 was down. Fics open in browser tabs were gone on the next refresh, and nobody knew when they'd be back. The tools that save fics either wait for you to say which ones, or keep the copies on someone else's server. Lanternshelf sits in the tray, follows your reading, and saves each work as a plain file you can open with or without it.

> **Status: planning.** Nothing to download yet. [ROADMAP.md](ROADMAP.md) says what gets built, in what order. The [design mockup](https://claude.ai/artifact/HBtu4vFVHiJkF8Axyn633H) shows where it's heading.

## Before and after

| When… | Today | With Lanternshelf |
|---|---|---|
| AO3 goes down | the fic in your tab is gone on refresh | it's on your PC, and opens where you stopped |
| a WIP updates | you download it again, if you remember | the new chapter is added to your copy |
| an author deletes or locks a work | it's gone | your copy stays, marked as gone from AO3 |
| you want that one fic again | search AO3, and hope it's still there | search your library by AO3's own tags |

## What it does

- **Follows your reading.** You sign in to AO3 once, and Lanternshelf saves the works in your History, Bookmarks and Marked for Later. Drag in a link to save a work right away.
- **Saves whole works,** with their tags, summary and notes, and adds new chapters as they come out.
- **A library laid out like AO3.** Filter by fandom, relationship, character, tags, rating, and complete or WIP. Sort by last read.
- **A reader in the app,** with your choice of theme, font, size and width. It remembers your place.

You keep reading on AO3 in your browser. Lanternshelf changes nothing about that.

## The promise

- **Your copies outlive everything.** Each work is a plain HTML file in a normal folder. It opens in any browser, without Lanternshelf. An update never replaces a saved work with less.
- **Gentle on AO3.** One request at a time, with waits between them. It backs off when AO3 is slow, and never fetches a work again that hasn't changed. AO3 runs on volunteers and donations, and your account should never be at risk.
- **Light.** A tray app that starts fast and uses little memory.

## What it will never do

- **Host, share or sell** anyone's work. Your copies are for you. The fic belongs to its author.
- **Feed anything to AI.**
- **Store your password.** Only the signed-in session is kept, encrypted by Windows.

Lanternshelf is a fan project. It isn't affiliated with or endorsed by AO3 or the Organization for Transformative Works.

## Alternatives

Checked against each tool's own pages on 2026-11-16. Lanternshelf's row is the plan, not a release.

| | Saves on its own | Where copies live | Updates WIPs | Runs as |
|---|---|---|---|---|
| **Lanternshelf** (planned) | yes, from your History, Bookmarks and Marked for Later | your PC, as HTML files | yes | a Windows tray app |
| AO3's Download button | no, one work at a time | your PC | no | AO3 itself |
| [FanFicFare](https://github.com/JimmXinu/FanFicFare) 4.63.0 | no, you say what to get | your PC | yes, when asked | a Calibre plugin or the command line |
| [WebToEpub](https://addons.mozilla.org/addon/webtoepub-for-baka-tsuki/) | no, one click per work | your PC, as EPUB | no | a browser extension |
| [AO3 Saver](https://addons.mozilla.org/addon/ao3-saver/) | yes, each work you open | its developer's server | only the chapter you're on, unless you open the full work | a browser extension |

**Pick FanFicFare** if you use Calibre, want EPUBs for an e-reader, or read on sites other than AO3. **Pick WebToEpub** to save the odd fic without installing an app. **Pick AO3's Download button** if you only want a few works kept. **Pick AO3 Saver** if you want your saved works reachable from any computer and don't mind where they're stored.

## Contributing

Issues are welcome. Open work and decisions are in [ROADMAP.md](ROADMAP.md).

## License

[Apache-2.0](LICENSE). The wordmark uses [Literata](https://github.com/google/fonts/tree/main/ofl/literata), under the SIL Open Font License 1.1.
