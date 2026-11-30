namespace WorkItemTracker.Api.Services;

using WorkItemTracker.Api.Models;

public interface IProjectService
{
    IEnumerable<Project> GetAll();
    Project? FindById(int id);
}
