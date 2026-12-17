namespace SemesterSurvival.Models;

public record Assignment(
    Guid Id,
    Guid ClassId,
    string Title,
    DateTime DueDate,
    double EstHours,
    double HoursDone,
    bool Done,
    string Notes
);
