namespace WorkItemTracker.Api.Services;

using WorkItemTracker.Api.Models;

public interface IProjectService
{
    IEnumerable<Project> GetAll();
    Project? FindById(int id);
    public Project Add(String name);
    public Project? UpdateProject(int id, String name);
    public bool DeleteProject(int id);
}
