using SemesterSurvival.Models;

namespace SemesterSurvival.Services;

public class DataService
{
    private readonly IStorageService _storage;

    private const string ClassesKey = "semester_survival_classes";
    private const string AssignmentsKey = "semester_survival_assignments";
    private const string SettingsKey = "semester_survival_settings";

    public DataService(IStorageService storage)
    {
        _storage = storage;
    }

    // --- Classes ---

    public List<SchoolClass> LoadClasses()
    {
        EnsureSeeded();
        return _storage.Get<List<SchoolClass>>(ClassesKey) ?? [];
    }

    public void SaveClasses(List<SchoolClass> classes)
    {
        _storage.Set(ClassesKey, classes);
    }

    public void AddClass(SchoolClass cls)
    {
        var classes = LoadClasses();
        classes.Add(cls);
        SaveClasses(classes);
    }

    public void UpdateClass(SchoolClass cls)
    {
        var classes = LoadClasses();
        var idx = classes.FindIndex(c => c.Id == cls.Id);
        if (idx >= 0) classes[idx] = cls;
        SaveClasses(classes);
    }

    public void DeleteClass(Guid id)
    {
        var classes = LoadClasses();
        classes.RemoveAll(c => c.Id == id);
        SaveClasses(classes);

        // Also delete assignments for this class
        var assignments = LoadAssignments();
        assignments.RemoveAll(a => a.ClassId == id);
        SaveAssignments(assignments);
    }

    // --- Assignments ---

    public List<Assignment> LoadAssignments()
    {
        EnsureSeeded();
        return _storage.Get<List<Assignment>>(AssignmentsKey) ?? [];
    }

    public void SaveAssignments(List<Assignment> assignments)
    {
        _storage.Set(AssignmentsKey, assignments);
    }

    public void AddAssignment(Assignment a)
    {
        var assignments = LoadAssignments();
        assignments.Add(a);
        SaveAssignments(assignments);
    }

    public void UpdateAssignment(Assignment a)
    {
        var assignments = LoadAssignments();
        var idx = assignments.FindIndex(x => x.Id == a.Id);
        if (idx >= 0) assignments[idx] = a;
        SaveAssignments(assignments);
    }

    public void DeleteAssignment(Guid id)
    {
        var assignments = LoadAssignments();
        assignments.RemoveAll(a => a.Id == id);
        SaveAssignments(assignments);
    }

    // --- Settings ---

    public Settings LoadSettings()
    {
        EnsureSeeded();
        return _storage.Get<Settings>(SettingsKey) ?? new Settings(DefaultFreeHours: 2.0);
    }

    public void SaveSettings(Settings settings)
    {
        _storage.Set(SettingsKey, settings);
    }

    // --- Backup / maintenance ---

    public void ReplaceAllData(List<SchoolClass> classes, List<Assignment> assignments, Settings settings)
    {
        SaveClasses(classes ?? []);
        SaveAssignments(assignments ?? []);
        SaveSettings(settings ?? new Settings(DefaultFreeHours: 2.0));
    }

    public int ClearFinishedAssignments()
    {
        var all = LoadAssignments();
        var removed = all.Count(a => a.Done);
        all.RemoveAll(a => a.Done);
        SaveAssignments(all);
        return removed;
    }

    public void ResetToSampleData() => SeedData();

    // --- Seeding ---

    private bool _seeded;

    private void EnsureSeeded()
    {
        if (_seeded) return;

        var existing = _storage.Get<List<SchoolClass>>(ClassesKey);
        if (existing == null || existing.Count == 0)
        {
            SeedData();
        }

        _seeded = true;
    }

    private void SeedData()
    {
        var now = DateTime.Now.Date;

        var classes = new List<SchoolClass>
        {
            new(
                Id: Guid.Parse("a1111111-1111-1111-1111-111111111111"),
                Name: "Data Structures",
                Color: "#6366f1",
                MeetingDays: [DayOfWeek.Monday, DayOfWeek.Wednesday],
                StartTime: TimeOnly.Parse("09:00"),
                EndTime: TimeOnly.Parse("10:30")
            ),
            new(
                Id: Guid.Parse("a2222222-2222-2222-2222-222222222222"),
                Name: "Calculus II",
                Color: "#f59e0b",
                MeetingDays: [DayOfWeek.Tuesday, DayOfWeek.Thursday],
                StartTime: TimeOnly.Parse("11:00"),
                EndTime: TimeOnly.Parse("12:30")
            ),
            new(
                Id: Guid.Parse("a3333333-3333-3333-3333-333333333333"),
                Name: "English Composition",
                Color: "#10b981",
                MeetingDays: [DayOfWeek.Friday],
                StartTime: TimeOnly.Parse("14:00"),
                EndTime: TimeOnly.Parse("16:30")
            )
        };

        var assignments = new List<Assignment>
        {
            new(
                Id: Guid.NewGuid(),
                ClassId: classes[0].Id,
                Title: "Binary Tree Lab",
                DueDate: now.AddDays(2),
                EstHours: 4.0,
                HoursDone: 0.5,
                Done: false,
                Notes: "Implement BST insert and search"
            ),
            new(
                Id: Guid.NewGuid(),
                ClassId: classes[1].Id,
                Title: "Integration by Parts HW",
                DueDate: now.AddDays(4),
                EstHours: 3.0,
                HoursDone: 0.0,
                Done: false,
                Notes: "Problems 5-25, odd"
            ),
            new(
                Id: Guid.NewGuid(),
                ClassId: classes[2].Id,
                Title: "Essay Draft #1",
                DueDate: now.AddDays(7),
                EstHours: 6.0,
                HoursDone: 1.0,
                Done: false,
                Notes: "1500 words on chosen topic"
            ),
            new(
                Id: Guid.NewGuid(),
                ClassId: classes[0].Id,
                Title: "Graph Traversal Assignment",
                DueDate: now.AddDays(9),
                EstHours: 5.0,
                HoursDone: 0.0,
                Done: false,
                Notes: "BFS and DFS implementations"
            )
        };

        var settings = new Settings(DefaultFreeHours: 2.0);

        _storage.Set(ClassesKey, classes);
        _storage.Set(AssignmentsKey, assignments);
        _storage.Set(SettingsKey, settings);
    }
}
