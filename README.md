# Semester Survival

A planner for students who also work full time. I built this because juggling a job and classes means my free study windows are short and unpredictable, so I need to know exactly what to hit when I sit down at night. The "Tonight" view is the core: I tell it how many hours I have free, and it builds a prioritized plan that fits those hours — splitting assignments if needed, putting overdue work first, and letting me log time as I go.

Live version: https://greysaurus.github.io/semester-survival/

## Features

- **Tonight** — enter how many free hours you have and get a prioritized study plan for the night. Overdue work comes first, assignments are split so the plan fits your hours exactly, and you can log time straight from the plan cards.
- **Week** — everything due in the next 7 days, grouped by day with remaining-hour totals, plus an overdue section at the top.
- **Assignments** — add and edit assignments per class, track estimated vs. logged hours, mark things done.
- **Classes** — manage your classes; each one has a color that carries through the whole app.
- **Settings** — default free hours, export/import JSON backups, clear finished work, reset to sample data.

## Tech Stack

- C# / Blazor WebAssembly (standalone PWA), .NET 11
- Plain CSS, mobile-first (built for a foldable phone)
- Data persisted in browser localStorage — no server, no account
- xUnit tests covering the planner logic

## Running It

```bash
dotnet run
```

Then open the local URL it prints.

## Tests

```bash
dotnet test
```
