# Semester Survival

A planner for students who also work full time. I built this because juggling a job and classes means my free study windows are short and unpredictable, so I need to know exactly what to hit when I sit down at night. The "Tonight" view is the core: I tell it how many hours I have free, and it builds a prioritized plan that fits those hours — splitting assignments if needed, putting overdue work first, and letting me log time as I go. There's also a week-ahead view, an assignment tracker with hour logging, and class management.

## Tech Stack

- C# / .NET 10
- Blazor WebAssembly (standalone PWA)
- Plain CSS, mobile-first
- Data persisted in browser localStorage

## Running It

```bash
dotnet run
```

Then open the local URL it prints (usually `https://localhost:5xxx`).
