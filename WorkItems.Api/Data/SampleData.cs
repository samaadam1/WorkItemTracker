namespace WorkItems.Api.Data;

using WorkItemTracker.Api.Models;

class SampleData
{
    public static List<Project> Projects { get; } = new List<Project>
    {
        new Project(1, "Website"),
        new Project(2, "Mobile App"),
        new Project(3, "Internal Tools"),
    };
}