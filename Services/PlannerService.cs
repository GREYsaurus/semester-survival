using SemesterSurvival.Models;

namespace SemesterSurvival.Services;

public record PlanItem(
    Assignment Assignment,
    double HoursTonight,
    double Score,
    bool IsOverdue
);

public class PlannerService
{
    public List<PlanItem> BuildPlan(IEnumerable<Assignment> assignments, double freeHours, DateTime now)
    {
        var candidates = new List<(Assignment A, double Remaining, double DaysUntilDue, double Score, bool Overdue)>();

        foreach (var a in assignments)
        {
            if (a.Done) continue;

            var remaining = a.EstHours - a.HoursDone;
            if (remaining <= 0) continue;

            var daysUntilDue = (a.DueDate.Date - now.Date).TotalDays;
            var score = remaining / Math.Max(daysUntilDue, 0.5);
            var overdue = daysUntilDue < 0;

            candidates.Add((a, remaining, daysUntilDue, score, overdue));
        }

        // Overdue items first (most overdue = smallest DaysUntilDue), then by Score descending
        var sorted = candidates
            .OrderBy(c => c.Overdue ? 0 : 1)
            .ThenBy(c => c.Overdue ? c.DaysUntilDue : double.MaxValue)
            .ThenByDescending(c => c.Score)
            .ToList();

        var plan = new List<PlanItem>();
        var hoursLeft = freeHours;

        foreach (var c in sorted)
        {
            if (hoursLeft < 0.25) break;

            var slice = Math.Min(c.Remaining, hoursLeft);
            var rounded = Math.Floor(slice * 4) / 4; // round down to nearest 0.25

            if (rounded < 0.25) continue;

            plan.Add(new PlanItem(
                Assignment: c.A,
                HoursTonight: rounded,
                Score: c.Score,
                IsOverdue: c.Overdue
            ));

            hoursLeft -= rounded;
        }

        return plan;
    }
}
