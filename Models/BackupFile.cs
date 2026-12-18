namespace SemesterSurvival.Models;

public record BackupFile
{
    public string Version { get; set; } = "1";
    public List<SchoolClass> Classes { get; set; } = [];
    public List<Assignment> Assignments { get; set; } = [];
    public Settings? Settings { get; set; }
}
