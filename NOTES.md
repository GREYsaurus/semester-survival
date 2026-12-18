# Notes

## What's done (v1.0)

- Classes and Assignments pages with full add/edit/delete, class colors used throughout
- Tonight planner: priority scoring (remaining hours / days until due), greedy fill that splits assignments to fit the free hours, hour logging from plan cards
- Week view: everything due in the next 7 days grouped by day, remaining-hour totals per day, overdue section at top
- Settings page: default free hours, JSON backup export/import with confirmation, clear finished assignments, reset to sample data
- Planner unit tests (xUnit) covering scoring order, greedy fill, rounding, and edge cases — all passing in CI before deploy
- GitHub Pages deployment via Actions; live at https://greysaurus.github.io/semester-survival/

## Choices made

- The app targets net11.0 because that's the SDK installed on my machine when I scaffolded it; the test project targets net10.0 as planned, and CI installs both runtimes so `dotnet test` works.
- The repo root is the SemesterSurvival folder itself (the .csproj sits at the top level), so the workflow publishes with `dotnet publish SemesterSurvival.csproj -c Release -o release` and deploys from `release/wwwroot`.
- The app project excludes the nested test folder from its compile glob, otherwise publishing the app would try to compile the xUnit test files.
- The test project links Models and PlannerService.cs directly instead of referencing the Blazor WASM project — keeps it fast and free of web dependencies.
- `<base href>` and the service worker base path are rewritten in CI to `/semester-survival/` for subfolder hosting; the source stays generic so local runs keep working at root.
- A copy of index.html is published as 404.html so deep links (e.g. /semester-survival/week) boot into the SPA instead of showing a GitHub error page.

## Known limitations / skipped

- GitHub Pages serves plain files with no content negotiation, so the app loads its uncompressed assets there; the .br/.gz variants published alongside are unused on Pages but would be used by hosts that do negotiate compression.
- Backup import replaces all data after confirmation — no merge mode yet.
- No offline-first polish beyond the default service worker caching.
