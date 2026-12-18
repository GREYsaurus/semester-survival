using SemesterSurvival.Models;
using SemesterSurvival.Services;
using Xunit;

namespace SemesterSurvival.Tests;

public class PlannerServiceTests
{
    private readonly PlannerService _planner = new();
    private static readonly DateTime Now = new(2026, 1, 15);
    private static readonly Guid ClassA = Guid.NewGuid();
    private static readonly Guid ClassB = Guid.NewGuid();

    // Fixed "now" helper: due date N days from now (negative = overdue).
    private static DateTime Due(int daysFromNow) => Now.Date.AddDays(daysFromNow);

    private static Assignment Make(string title, int daysFromDue, double estHours, double hoursDone, bool done = false)
        => new(Guid.NewGuid(), ClassA, title, Due(daysFromDue), estHours, hoursDone, done, "");

    [Fact]
    public void Overdue_items_come_first_even_with_a_lower_score()
    {
        // A is overdue (score 2); B is not overdue but has a higher score (5).
        var a = Make("Overdue item", -1, estHours: 1, hoursDone: 0);   // remaining 1, days -1 -> score 1/0.5 = 2
        var b = Make("Future item", 2, estHours: 10, hoursDone: 0);    // remaining 10, days 2 -> score 10/2 = 5

        var plan = _planner.BuildPlan([a, b], freeHours: 2, now: Now);

        Assert.Equal(2, plan.Count);
        Assert.Same(a, plan[0].Assignment);
        Assert.True(plan[0].IsOverdue);
        Assert.Same(b, plan[1].Assignment);
        Assert.False(plan[1].IsOverdue);
    }

    [Fact]
    public void Greedy_fill_splits_across_items()
    {
        // Essay due tomorrow (score 5) + Problem Set due in 4 days (score 2), 6 free hours -> 5h + 1h.
        var essay = Make("Essay", 1, estHours: 5, hoursDone: 0);       // score 5/1 = 5
        var problemSet = Make("Problem Set", 4, estHours: 8, hoursDone: 0); // score 8/4 = 2

        var plan = _planner.BuildPlan([essay, problemSet], freeHours: 6, now: Now);

        Assert.Equal(2, plan.Count);
        Assert.Same(essay, plan[0].Assignment);
        Assert.Equal(5.0, plan[0].HoursTonight, precision: 3);
        Assert.Same(problemSet, plan[1].Assignment);
        Assert.Equal(1.0, plan[1].HoursTonight, precision: 3);
    }

    [Fact]
    public void Leftovers_under_a_quarter_hour_are_skipped()
    {
        // A fills most of the time; the leftover (0.1h) is under 0.25 so B gets nothing.
        var a = Make("Big task", 1, estHours: 4, hoursDone: 0);   // score 4/1 = 4
        var b = Make("Other task", 5, estHours: 10, hoursDone: 0); // score 10/5 = 2

        var plan = _planner.BuildPlan([a, b], freeHours: 2.1, now: Now);

        Assert.Single(plan);
        Assert.Same(a, plan[0].Assignment);
        Assert.Equal(2.0, plan[0].HoursTonight, precision: 3);
    }

    [Fact]
    public void Done_and_zero_remaining_items_are_skipped()
    {
        var done = Make("Finished", 1, estHours: 5, hoursDone: 5, done: true);
        var zeroRemaining = Make("All logged", 1, estHours: 3, hoursDone: 3); // remaining 0
        var active = Make("Active", 2, estHours: 2, hoursDone: 0);

        var plan = _planner.BuildPlan([done, zeroRemaining, active], freeHours: 5, now: Now);

        Assert.Single(plan);
        Assert.Same(active, plan[0].Assignment);
    }

    [Fact]
    public void Slices_round_down_to_quarter_hour_steps()
    {
        // 2.7 available rounds down to 2.5 (not up to 2.75).
        var a = Make("Task", 1, estHours: 3, hoursDone: 0);

        var plan = _planner.BuildPlan([a], freeHours: 2.7, now: Now);

        Assert.Single(plan);
        Assert.Equal(2.5, plan[0].HoursTonight, precision: 3);
    }

    [Fact]
    public void Zero_free_hours_returns_an_empty_plan()
    {
        var a = Make("Task", 1, estHours: 3, hoursDone: 0);

        var plan = _planner.BuildPlan([a], freeHours: 0, now: Now);

        Assert.Empty(plan);
    }

    [Fact]
    public void Total_planned_never_exceeds_free_hours()
    {
        var a = Make("Task A", 1, estHours: 5, hoursDone: 0); // score 5/1 = 5
        var b = Make("Task B", 2, estHours: 5, hoursDone: 0); // score 5/2 = 2.5
        var c = Make("Task C", 3, estHours: 5, hoursDone: 0); // score 5/3 ~= 1.67

        const double freeHours = 7;
        var plan = _planner.BuildPlan([a, b, c], freeHours: freeHours, now: Now);

        Assert.NotEmpty(plan);
        var total = plan.Sum(p => p.HoursTonight);
        Assert.True(total <= freeHours + 1e-9, $"Total {total} exceeded free hours {freeHours}.");
    }
}
