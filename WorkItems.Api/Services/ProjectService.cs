namespace WorkItemTracker.Api.Services;

using WorkItemTracker.Api.Models;
using WorkItems.Api.Data;

public class ProjectService : IProjectService
{

    private readonly List<Project> _projects = SampleData.Projects;


    public IEnumerable<Project> GetAll()
    {
        return _projects;
    }

    public Project? FindById(int id)
    {
        if (_projects.FirstOrDefault(p => (p.Id == id)) is Project project)
        {
            return project;
        }
        return null;
    }


}
