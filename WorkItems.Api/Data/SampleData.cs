namespace WorkItems.Api.Data;

using WorkItemTracker.Api.Models;

class SampleData
{
    public static List<Project> Projects { get; } = new List<Project>
    {
        new Project(1, "Website", DateTime.UtcNow),
        new Project(2, "Mobile App", DateTime.UtcNow),
        new Project(3, "Internal Tools", DateTime.UtcNow),
    };
}