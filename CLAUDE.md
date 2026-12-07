# DemoZoo.Net

Typed .NET client for the Demozoo API (`src/DemoZoo.Net`, NuGet package) and an MCP stdio
server on top of it (`src/DemoZoo.Net.Mcp`, `dotnet tool` `demozoo-mcp`). Layout, packaging and
build mirror the sibling repos ScatMan and ScatGirl.

## Build

- `./build.cmd Test` builds and runs all `*Tests` projects (Fallout, `build/Build.cs`).
- `./build.cmd Pack` writes `DemoZoo.Net` (+ `.snupkg`) and `DemoZoo.Net.Mcp` to `artifacts/`.
- Versions come from Nerdbank.GitVersioning (`version.json`); never set them by hand.
- Never push or publish to NuGet without the user's go-ahead.

## Demozoo API facts

- The API requires `Authorization: Api-Key <token>`; `Token`/`Bearer` get 403. The key lives in
  the env var `DEMOZOO_API_KEY`. Never print or log it.
- `https://demozoo.org/search/live/?q=...&category=...` needs no key. The HTML pages sit behind
  a Cloudflare challenge; do not scrape them.
- Dates can be partial ("1988", "2015-11"): keep them as strings.
- In placings and results `position` is an int; `ranking` and `score` are strings, often "".
- `releasers/{id}/productions/` returns a plain array, not a page. Pages hold 100 items.
- Live and integration tests run only when `DEMOZOO_API_KEY` is set (`[LiveApiFact]`).

## Working style

**Think before coding.** State assumptions; if several readings exist, name them. If a simpler
approach exists, say so. Reproduce a bug with a failing test before fixing it.

**Simplicity first.** Minimum code that solves the problem; nothing speculative, no abstractions
for single-use code, no configurability that was not asked for.

**Surgical changes.** Touch only what the task needs. Match existing style. Mention unrelated
dead code, do not delete it. Remove only the orphans your change created.

## Code style (C#)

Code is read ten times more than written: optimise for the reader.

- **Abstraction first.** Class sections in this order, with the commented section headers used
  throughout the code: INTERNAL TYPES, FIELDS, EVENTS, PROPERTIES, CONSTRUCTORS, METHODS.
  Public before private, instance before static, callers above callees. Constants are fields.
- **Sealed by default.** Open a type only when the design needs substitution (e.g. the summary
  records that detail records extend).
- **Small methods.** Private methods about 15 lines at most; extract and name the steps.
  Soft line length 100 characters; keep flat calls compact.
- **Early returns**, guard clauses first.
- **Modern C#**: `var`, pattern matching, `is { }` / `is null` instead of `!= null` / `== null`,
  records, primary constructors, target-typed `new()`, expression-bodied members.
- **Default by omission**: no `private` on members, no `internal` on top-level types.
- **Naming**: `_camelCase` private fields, PascalCase otherwise, verb-noun methods.
- **Docs**: `///` XML docs on types and members; `//` only for a non-obvious WHY inside a
  method, at most one per method body.
- **Tests** are named after the project they test (`DemoZoo.Net.Tests`), use xunit + Shouldly
  and canned JSON under `Fixtures/`.

## Git

- Commits: imperative mood, first line at most 50 characters, body wrapped at 72, one logical
  change per commit. Amend an unpushed commit instead of adding a fixup commit.
- Branches: `feature/…`, `fix/…`, `refactor/…`, `docs/…`.
- All repository content is in English.
