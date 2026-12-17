namespace SemesterSurvival.Models;

public record SchoolClass(
    Guid Id,
    string Name,
    string Color,
    List<DayOfWeek> MeetingDays,
    TimeOnly StartTime,
    TimeOnly EndTime
);
