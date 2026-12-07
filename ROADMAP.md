# Roadmap

Lanternshelf is a Windows tray app (.NET 10, Avalonia 12) that keeps the AO3 fics the owner downloads as a library of their own. This file lists the milestones to build, what's out of scope, and every decision so far with its reason.

## Architecture characteristics

What the design must protect, in this order when two conflict. Everything else gets ordinary good design.

1. **Copies outlive everything.** Plain HTML files in a normal folder, which open in any browser without the app. The search index can be rebuilt from the files. An update never replaces a saved work with less.
2. **Asks AO3 for nothing.** The owner downloads in their own browser, and the app only takes in the file. No request to AO3, no sign-in, nothing that can burden the site or put the owner's account at risk.
3. **Light in the background.** A tray app that starts fast and uses little memory.

## M0: Placeholder

- [x] A solution with `Lanternshelf.Core` (no Avalonia), `Lanternshelf.Desktop` and `Lanternshelf.Tests`, on .NET SDK 10.0.404 or later, with nullable on and warnings as errors.
- [x] A static library screen from the mockup, filled with invented works, and a tray icon that opens and hides it.
- [x] Guard tests, each with a positive control: Core never references Avalonia, and only the one AO3 client and the update check may use the network.
- [x] CI on Windows: build, tests, format, a NativeAOT publish free of warnings, and gitleaks.

**Done when:** CI passes; the NativeAOT build opens from the tray and shows the static library; and each guard test fails on a deliberate violation.

**Done 2026-12-02,** in [#1](https://github.com/hazeliscoding/lanternshelf/pull/1). CI passed ([run](https://github.com/hazeliscoding/lanternshelf/actions/runs/46965696339)). The NativeAOT build (18.5 MB) opened the library on Windows 11, and a click on its tray icon hid the window and brought it back. A throwaway pull request that planted a network call and a UI name in Core failed on both guards ([#2](https://github.com/hazeliscoding/lanternshelf/pull/2), [run](https://github.com/hazeliscoding/lanternshelf/actions/runs/46968920073)). Not checked by hand: Quit in the tray menu, which a test covers only up to the window closing.

## M1: Ask AO3, gently (spike)

A throwaway spike against live AO3 with the owner's account, to settle how the app would fetch works itself.

- [x] Read AO3's Terms of Service and ToS FAQ directly. Until then, the wording this plan rests on comes from search summaries.
- [ ] Settle how the app signs in: AO3's own sign-in page in an embedded browser, or a form of its own. Either way, only the session is kept.
- [ ] Settle where a work is saved from: the full-work view, or AO3's HTML download. `robots.txt` disallows `/downloads/` for crawlers.
- [ ] Settle how to spot a new chapter without fetching the work, and how often History is checked.
- [ ] Settle the limits: the wait between requests, and what counts as slow.

**Closed unfinished on 2026-12-07.** AO3 served the spike's sign-in and one page of History once, and never a work page. The app no longer fetches, so the open boxes wait with "Fetching for the owner" under Later. What was observed is under Decisions. `spike/Ao3Spike` stays for that day; its header has the commands.

## M2: Take in a download

The owner clicks Download on AO3 in their browser and chooses HTML. Lanternshelf does the rest.

- [x] Read one of AO3's HTML downloads, saved by the owner in their browser: what it carries (tags, summary, notes, chapters, the work's address) and how it names its work. Fixtures are invented works in that shape.
- [x] The library folder: settle its layout and file names, and whether a copy is AO3's file unchanged. Recommended: unchanged.
- [x] Take in a download from a watched folder, or a file dragged onto the window. Settle which folder, and whether the file is moved or copied. A file that isn't an AO3 download is never touched.
- [x] Writes are atomic. A fuller download of the same work replaces the copy and the old one becomes a version; one with fewer chapters or less text is kept as a version beside the copy, never over it.

**Done when:** with invented downloads, tests show a download taken in and reopened, the same work downloaded twice giving one copy and one version, a shorter download kept beside the fuller copy, a crash mid-write leaving the old file whole, and a file that isn't an AO3 download left alone; the owner downloads a work in their browser and its copy appears in the library folder without touching the app; and that copy opens in a browser with the app closed.

**Done 2026-12-07.** 36 tests pass, among them each case above. The NativeAOT build took two works the owner had downloaded in their browser from Downloads into `Works` on their Google Drive folder, named with their numbers and byte for byte as AO3 gave them, and left Downloads empty of them. The first try filed them under `Documents` because the app didn't see the library setting, and four copies of the app were running; both are fixed below. Not checked by hand: a file dragged onto the window, a download with several chapters, and a real re-download of an updated work.

M3 (Follow your reading) moved to Later on 2026-12-07. The numbers after it stay, so earlier decisions still point at the right milestone.

## M4: Library and reader

- [ ] The library as a list or a grid, with tag filters and sorting by last read, from an index rebuilt from the files.
- [ ] The work panel: chapters and saved versions.
- [ ] The reader: theme, font, size and width, with the place kept.
- [ ] Reading colours follow Windows contrast themes, and text contrast meets WCAG 1.4.3.
- [ ] Geist bundled as static TTF files, and the mockup's own title bar in place of the system one.
- [ ] Settings, the empty state, and the mockup's remaining views, except those for following (sign-in, Archive Activity, the offline banner), which wait under Later.

**Done when:** deleting the index and reopening gives the same library; tests cover each filter and the kept place; and the owner has read a whole work in the reader.

## M5: Motion and footprint

- [ ] The mockup's motion: its four timings and two curves, rows rising in, the list-to-grid glide, the title morph and the breathing lantern, built the way Hedgequill builds its motion: one `Themes/Motion` that holds the timings and curves and can switch everything off. Settle first which need composition animations.
- [ ] Reduce motion, from the setting or from Windows, drops every timing to 0.
- [ ] Looping animations stop while the window is hidden.
- [ ] Measure startup time and tray memory, and record both here.

**Done when:** the owner has compared each motion with the mockup side by side and found none missing or cheaper; a test finds no animation running with the window hidden or with reduce motion on; and the measured startup time and tray memory are written under Decisions as the numbers to keep.

## M6: 1.0

- [ ] A signed Setup that updates itself through Velopack from GitHub Releases, as Hedgequill does. Settle first when an update installs: a tray app rarely closes, and it must never restart in the middle of taking in a download.
- [ ] `CONTRIBUTING.md`, `SECURITY.md`, screenshots in the README, and Help.

**Done when:** the release installs on a clean Windows runner and updates itself to a test release; and after a month of the owner's reading, every work they downloaded opens from the library folder with AO3 unreachable.

## Later

- **Fetching for the owner,** the first plan: sign in, follow History, Bookmarks and Marked for Later, add new chapters, flag works deleted or locked on AO3, save a dragged-in link, and show Archive Activity. All of it through one gentle request queue, with only the session kept. It waits until AO3 serves work pages to a program that says what it is. M1's open boxes and the 2026-12 observations are where to start.
- Taking in AO3's other download formats, such as EPUB.
- A button that opens a work's AO3 page in the browser, to download it again.
- macOS and Linux.
- The owner's own shelves, folders and ratings.

## Not planned

- Hosting, sharing or selling works.
- Anything that feeds works to AI.
- A browser extension.
- Storing the AO3 password.

## How we'll know it works

A dogfooding log, then public signals after release (issues, downloads). The test that matters: the next time AO3 is unreachable, everything the owner has saved still opens.

## Decisions

### 2026-11-16

- **A copy of every AO3 fic the owner reads, kept on their own PC.** Why: fics open in tabs were lost in the outage of 2026-10-29 to 2026-11-15. Reading stays on AO3 in the browser.
- **A desktop app only, no browser extension.** Why: an extension and an app are two things to maintain. Gave up: saving from the page the browser already loaded, which would add no traffic to AO3. The app fetches pages itself. (Last sentence superseded 2026-12-07: the app fetches nothing.)
- **The app signs in to AO3 and follows History, Bookmarks and Marked for Later.** It saves whole works, updates them, and saves a dragged-in link right away. Only the session is stored, encrypted by Windows. Gave up: working without an account, and any way for the app to sign in again by itself. (Superseded 2026-12-07; now under Later.)
- **The first library has AO3's tags only:** filters, sort by last read, flags for deleted or locked works, and a reader that keeps the place. Gave up: the owner's own shelves, folders and ratings, which wait under Later.
- **Free and open source, in a public repo.** Why: AO3's ToS FAQ forbids apps that paywall AO3 content (wording from a search summary, to be read directly in M1), and fandom turned on ao3.life for reposting and selling. Gave up: any income from it.
- **Windows only for now.** Why: it's the owner's platform, and it avoids Apple's yearly notarization fee and a second set of builds to test. Gave up: Mac and Linux readers, for now.
- **The three architecture characteristics above.** (The second was "Gentle on AO3" until 2026-12-07.) Gave up: speed of saving, since gentle comes before fast, and a compact database as the store, since files come first.
- **Never: hosting, sharing, selling, AI, or storing the password.**
- **The name is Lanternshelf.** No GitHub user, organization, repo or winget package had it. Dropped: "Archive of My Own" (too close to the OTW's name), Otterkeep (taken) and Lanternleaf. Not checked: the Microsoft Store, USPTO, and who holds `lanternshelf.com`.
- **The [mockup](https://claude.ai/artifact/HBtu4vFVHiJkF8Axyn633H) directs the design, and the app keeps its motion.** Gave up: the freedom to redesign in code.
- **Avalonia with NativeAOT, and Velopack for updates.** Why: it's what the owner's other tray apps use, and NativeAOT keeps the tray footprint small. Gave up: reflection-based libraries.

### 2026-12-02

- **Apache-2.0.** Why: it matches the owner's other apps, and its patent grant costs nothing. Gave up: a copyleft license that would keep forks open. No license can stop someone selling a fork; the Never list is this project's promise, not a legal term.
- **The app updates itself, as Hedgequill does:** Velopack, from this repo's GitHub Releases. Why: a tray app nobody reopens would otherwise stay on its first version, and a fix to how it asks AO3 has to reach everyone. Gave up: an app with no network use besides AO3. The update check is the one other request, and it sends nothing about the reader.
- **M0 opens the window at launch and keeps the system title bar.** Why: a placeholder should show itself. Gave up, for now: starting hidden in the tray, and the mockup's own title bar, which M4 adds.
- **AO3's terms allow what Lanternshelf does, and forbid what it never will.** Read on 2026-12-02: the Terms of Service (effective 2024-11-19), the ToS FAQ and `robots.txt`.
  - The FAQ generally allows bots and scraping whose purpose breaks no policy. It forbids them for spam, commercial promotion, commercial generative AI, and an app that hosts or paywalls AO3 content. It calls charging for an app that gates works, or copying works to sell, a violation.
  - The terms forbid commercial use of content, and interfering with or disrupting the site. AO3 may limit bots through `robots.txt`, ask a program that causes problems to stop, or ban it.
  - `robots.txt` disallows `/downloads/`, `/works?` and the searches for every agent. A work's own page with `view_full_work=true` isn't disallowed.
  - None of the three gives a number for how often a program may ask. The limits rest on what M1 observes, and on staying far below a person's pace.
  - This replaces the search summaries behind the 2026-11-16 decisions. They hold. One wording was too strong: AO3 says it may ban a program, not that it bans accounts. `AGENTS.md` now says so.
- **Seen signed out, in a browser, the same day. Recommended, not decided, until the spike has run with the owner's session:**
  - Sign-in is a plain form (`user[login]`, `user[password]`, a form token) with no CAPTCHA on it, so a form of the app's own looks possible. An embedded browser would add a browser engine to a tray app.
  - The full-work view returned a three-chapter work whole in one request (14 KB sent, 50 KB of HTML), with its tags, summary, notes and statistics. With `/downloads/` disallowed, save from the full-work view.
  - Every work in a listing carries its chapter count and its date, so one page of twenty should tell which works changed without fetching any of them.
- **Motion is a feature, as in Hedgequill, and M5 isn't done until the owner has compared it with the mockup.** Why: the owner asked for motion of Hedgequill's quality, and a test can show an animation runs, not that it feels right. Gave up: closing M5 on tests alone.
- **Observed 2026-12-02: AO3 refused the spike's first request.** `GET /users/login` came back `429 Too Many Requests` from Cloudflare in 452 ms, with an empty body and no `Retry-After`. A single `curl` earlier that day got the same. A browser on the same PC loaded seven pages in between without trouble. So it wasn't the pace: something at AO3's edge turns away a program that isn't a browser, at least for now, three weeks after the outage. The spike stopped there, as built. Lanternshelf won't disguise itself as a browser to get past it. Open, and the owner's to settle: whether to wait and ask again, to fetch through an embedded browser, or to reopen the decision against a browser extension.
  - Superseded in part by the next entry: "turns away a program that isn't a browser" was too strong.
- **Observed 2026-12-03, 04:49 UTC: the spike signed in and read History, then AO3 refused the work.** Same program, same honest User-Agent, four requests in two minutes.
  - `GET /users/login`: 200 in 8.4 s. `POST /users/login`: 200 in 35.6 s, signed in. So a form of the app's own works, and nothing asked for a CAPTCHA.
  - `GET /users/<name>/readings`: 200 in 52.5 s, 150 KB. All 20 works carried a chapter count, a date and a visit note ("Latest version." on every one), so one History page can say which works changed.
  - `GET /works/<id>?view_full_work=true`: `429` from Cloudflare in 204 ms, empty body, no `Retry-After`. The spike stopped there.
  - What it shows: AO3's edge doesn't refuse this program outright. What it doesn't show: whether the edge counts requests per address (the fourth here; on 2026-12-02 the first, after browser pages from the same PC) or treats `/works/` differently. Answers taking 8 to 52 seconds say AO3 is still strained, so the waits M1 settles should be long.
  - Still open: where a work is saved from, and the limits. The full-work view has not yet been fetched by the program.
- **Observed 2026-12-07, 14:32 UTC, signed out: the same work refused again, a second work not refused but never answered.**
  - The work refused on 2026-12-03 (rated Mature): `429` from Cloudflare in 396 ms, as the first request in four days. So the refusal isn't a count of this program's requests.
  - A second work (not Mature), asked seconds later: no refusal. The connection opened and AO3 sent nothing for 60 s, when the spike gave up. That is slowness, not a block, and it rules out a blanket rule against programs on `/works/`.
  - Not known: why the first work is refused. Its rating is one difference between the two; two works can't show it's the cause. The full-work view still hasn't been fetched by the program.
  - 14:40 UTC, the second work asked again, alone: `429` from Cloudflare in 520 ms. So the refusal isn't tied to one work or its rating, and "rules out a blanket rule" above was too strong. Across all runs the program has asked for a work page five times: four refused at the edge, one never answered, none served. Sign-in and History were served once and refused once.
  - Where that leaves M1: sign-in by the app's own form and History as the change check have evidence. Saving a work has none, and more runs would only be retries. The spike rests until AO3 says something or the owner picks another route.
  - The spike now logs a request with no answer and stops, instead of crashing, and waits up to 120 s.

### 2026-12-07

- **Lanternshelf takes in what the owner downloads, and asks AO3 for nothing.** The owner clicks AO3's Download button in their browser and chooses HTML. The app picks the file up from a watched folder or a drag, files it in the library folder and keeps earlier versions. This supersedes the 2026-11-16 decision that the app signs in and follows the owner's lists.
  - Why: across five runs AO3's edge never served a work page to the spike, and no cause could be found. Users of other tools that fetch for themselves report the same since 2026-11-15, and the maintainers who won't disguise their tools are waiting. A browser passes, and Lanternshelf won't pretend to be one. An app that asks for nothing can't be refused, adds no load to AO3 and can't put the owner's account at risk.
  - Gave up: saving on its own, noticing new chapters, flagging works deleted or locked on AO3, and saving a dragged-in link. The owner downloads a work again to update it. The mockup's sign-in, Archive Activity and offline banner aren't built. All of it waits under Later.
  - M1 is closed unfinished, M3 moved to Later, and M2 became "Take in a download".
- **The second architecture characteristic is now "Asks AO3 for nothing".** It was "Gentle on AO3". Why: the gentlest request is none. Gave up: nothing the smaller design still had.
- **Only the update check may use the network.** The network guard's list drops the AO3 client and keeps `Desktop/Updates/Updater.cs`. Why: with no fetching there is no reason for a second file. Gave up: nothing until fetching returns, when the client is added back by a decision here.
- **Copies come from AO3's HTML download only.** Why: copies stay plain HTML, and it's the one format AO3 offered on 2026-12-02. Gave up: EPUB and the rest, under Later.
- **Read 2026-12-07: one HTML download, saved by the owner in their browser (one chapter, 26 KB).** It stays on the owner's PC; fixtures are invented works in this shape.
  - One self-contained XHTML file: one `<style>` block, no script, nothing loaded from elsewhere. It opens offline as it is.
  - `#preface` names the work: a `p.message` with the title and a link to `https://archiveofourown.org/works/<number>`. That number is how a download is known to be AO3's and which work it is. The file name is the title with punctuation dropped, and no number.
  - `dl.tags` carries Rating, Archive Warning, Category, Fandom, Relationship, Characters, Additional Tags, Language and Stats. Stats reads `Published: <date> Words: <n> Chapters: <n>/<n>`, enough to tell a fuller download from a shorter one.
  - Then the title in `h1`, the author in `div.byline a[rel=author]`, and Summary and Notes as `blockquote.userstuff`. The text is in `#chapters`, and end notes in `#afterword #endnotes`.
  - Not seen: a download with several chapters, so how chapters are marked inside `#chapters`, and whether Stats gains an updated date, are still to be read.
- **The library folder has `Works` and `Versions`, flat, and a copy is AO3's file unchanged.** A copy is named as AO3 named the download, plus the work's number: `Title (12345).html`. A version adds the time of its file: `Title (12345) 2026-12-07 104300.html`. Why: a work has many fandoms and pairings, so folders by tag would force one; the number keeps two works with one title apart and matches a new download to its copy; and an untouched file is exactly what AO3 gave. Gave up: names that sort by author, and any tidying of AO3's HTML.
- **The watched folder is the Windows Downloads folder, and a download taken in is moved, not copied.** A file dragged onto the window, or saved by hand into `Works`, is taken in the same way. Why: the owner clicks Download on AO3 and does nothing else, and Downloads doesn't fill with duplicates. The file is removed only after its copy is written under a temporary name, checked for size and renamed. Gave up: leaving the owner's original where the browser put it.
- **"Less" means fewer chapters or fewer words than the copy, by AO3's own Stats line.** A download with either is kept in `Versions` and the copy stays. One with the same or more of both replaces the copy, and the old copy goes to `Versions` first. Identical downloads are dropped. Gave up: comparing the text itself, so a rewrite of the same length replaces the copy; the old one is still in `Versions`.
- **Until Settings arrives in M4,** the library folder is `Documents\Lanternshelf`, or the `LANTERNSHELF_LIBRARY` environment variable, and Downloads is `Downloads` in the user's profile. Gave up, for now: finding a Downloads folder the owner has moved, which needs a native call the network guard bans.
- **One Lanternshelf runs per user.** A second start ends at once. Why: on the first real try four were running, each watching Downloads and racing for the same file. Gave up, for now: bringing the first one's window forward when a second is started.
- **The library setting is also read from the user's own environment,** not only the one the app was started with. Why: a program started from a terminal opened earlier doesn't see a variable set since, which sent the first real downloads to `Documents`.
