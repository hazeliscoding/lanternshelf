# AGENTS.md

These are the working rules for agents in this repo. Lanternshelf is a Windows tray app (.NET 10, Avalonia 12, Apache-2.0) that keeps the owner's own copy of every AO3 fic they read.

## Sources of truth

- `README.md`: the pitch and the promise.
- `ROADMAP.md`: decisions already made, the milestones to build, and what's out of scope. Check it before proposing features, and respect its decisions unless the owner reopens them. Work from the next unchecked item, tick it off when it's done, and don't build past the current milestone without asking. Record new decisions there, dated, each with its reason and what it gives up, in the same change that needs them. Mark a changed decision superseded; don't delete it.
- New work goes in `ROADMAP.md` too: a box in a milestone, or a Later idea until it has one. GitHub issues are for bug reports and contributors' tasks, never roadmap work. Don't add plan, spec or backlog documents.
- **The mockup** is the reference for layout, states, copy and motion: <https://claude.ai/artifact/HBtu4vFVHiJkF8Axyn633H>. Build what it shows; don't redesign in code. `docs/brand/tokens.md` holds its colors, type and motion values, and `docs/brand/` the lantern mark.

## Hard rules

- **Never host, share, sell or feed AI.** No upload, export-to-web, sync server, sharing link or AI feature, and no code that sends a saved work anywhere. The works belong to their authors, AO3's terms forbid apps that host or paywall its content, and fandom shut down a site that did.
- **Gentle on AO3.** Every request to AO3 goes through the one request queue: one at a time, a wait between requests, back-off when AO3 is slow or erroring, and no fetch of a work that hasn't changed. Never add a second path to AO3, run requests in parallel, retry in a tight loop, or loosen a limit without the owner. AO3's terms forbid disrupting the site and let it ban a program that causes problems, and the account at risk is the owner's.
- **Never store the password.** Only the signed-in session is kept, encrypted with Windows DPAPI. The password is never written to disk, a log, a test or a crash report. A leaked session expires; a leaked password doesn't.
- **Never replace a saved work with less.** Write atomically (temporary file, then replace). When an update has fewer chapters or less text than the copy, or AO3 says the work is deleted or locked, the copy stays and the new state is recorded beside it. The app exists for the day AO3 has less than the reader does.
- **Copies stay plain HTML** that opens in any browser without Lanternshelf. The index is a cache rebuilt from the files; never keep anything only in the index.
- **The UI follows the mockup,** including its motion: four timings (140, 220, 300 and 420 ms), the ease-out curve `cubic-bezier(.22,1,.36,1)` and the light spring `cubic-bezier(.3,1.12,.5,1)`. Every timing drops to 0 when the Reduce motion setting or Windows' own is on. Looping animations stop while the window is hidden, so the tray app stays light.
- **Tests and fixtures use invented works, never a real fic,** and never the owner's History. This repo is public, and a real fic in it would be hosting one.
- **Tests never call live AO3.** They run against a fake. Only M1's spike (`spike/Ao3Spike`), run by hand by the owner, touches the real site. Never run it for them: it asks for their password.

## Code

- .NET 10 with nullable on and warnings as errors.
- `Lanternshelf.Core` holds saving, the request queue, the index and the AO3 client, and never references Avalonia. `Lanternshelf.Desktop` is the app. `Lanternshelf.Tests` holds the tests.
- NativeAOT must stay free of warnings: no reflection-based serialization. Use source generators.
- `SampleLibrary` holds the invented works the placeholder screen shows. It goes when the library folder arrives.
- The network guard allows two files, `Core/Ao3/Ao3Client.cs` and `Desktop/Updates/Updater.cs`. Add a file to its list only with a decision in `ROADMAP.md`.
- Structural rules get tests. When a decision is a rule about the code's shape, add a test that fails when it's broken, with a positive control.

## Brand

- The logo is the lantern in `docs/brand/`. Use the lockup SVGs; don't re-typeset the wordmark with a web font. `scripts/make_lockup.py` rebuilds the lockups from the marks, and its header has the command.

## Dependencies

- **A special-purpose library** (an HTML parser, an installer framework): add it yourself, with its reason in the commit message. Check that it works under NativeAOT first.
- **A general-purpose helper:** only after checking that nothing in the project already does the job.
- **A framework:** never without asking the owner.
- **Anything that makes its own network requests:** never, beyond Velopack for the update check.

## Glossary

One meaning per term. Use these words in code, docs and commits.

- **Work:** one fic on AO3, whole, with its chapters, tags, summary and notes.
- **Copy:** a work as saved on this PC, in one HTML file.
- **Version:** an earlier state of a copy, kept when the work changed.
- **Library folder:** the normal folder that holds every copy.
- **Index:** the search data built from the library folder. Deleting it loses nothing.
- **Session:** what AO3 gives a signed-in browser. It's the only credential kept.
- **Request queue:** the single path to AO3, which enforces the gentle limits.
- **Gone:** a work AO3 now reports as deleted or locked. Its copy stays.

## Commands

- `dotnet build` builds everything. `dotnet test --project tests/Lanternshelf.Tests` runs the tests, the guards among them. `dotnet format --verify-no-changes` checks style, as CI does.
- `global.json` pins .NET SDK 10.0.404 or later, because older 10.0 SDKs bring a NativeAOT compiler with a known vulnerability. It looks in a repo-local `.dotnet/` first (git-ignored), then the system install.
- `dotnet publish src/Lanternshelf.Desktop -c Release -r win-x64 -o artifacts/aot -warnaserror` builds the NativeAOT app. With Visual Studio 18, put `%ProgramFiles(x86)%\Microsoft Visual Studio\Installer` on `PATH` first, or the link step fails because `vswhere.exe` isn't found.
- `uv run --no-project --with resvg-py --with pillow python -I scripts/make_icons.py docs/brand` rebuilds the app icons from `app-icon.svg`.
- `src/Lanternshelf.Desktop/Assets/Fonts/SOURCES.md` says where each bundled font came from and how to rebuild it.

## Working style

- **Commits:** [Conventional Commits](https://www.conventionalcommits.org/) (`feat:`, `fix:`, `docs:`, `chore:`, `test:`, `ci:`, `build:`, `refactor:`). Keep each commit atomic, and use a scope when it adds clarity.
- **No AI attribution** in commits or pull requests: no `Co-Authored-By` trailers, no "Generated with" lines and no session links.
- **Checks:** automate acceptance checks instead of handing manual steps to the owner.
- **Validation:** evidence comes from dogfooding and public signals (issues, downloads). Don't plan interviews, recruiting or outreach.
- **Docs:** short and concise.
- **Code comments:** explain why, not what.
