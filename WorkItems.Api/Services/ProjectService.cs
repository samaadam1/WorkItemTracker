namespace WorkItemTracker.Api.Services;

using WorkItemTracker.Api.Models;
using WorkItems.Api.Data;

public class ProjectService : IProjectService
{

    //private readonly List<Project> _projects = SampleData.Projects;
    private readonly List<Project> _projects = new();

    public ProjectService()
    {
    }

    public Project Add(String name)
    {
        int newId = _projects.Count + 1;
        Project project = new Project(newId, name, DateTime.UtcNow);
        _projects.Add(project);
        return project;
    }

    public Project? UpdateProject(int id, String name)
    {
        Project? project = FindById(id);
        if (project == null)
        {
            throw new DomainException($"Project with id {id} not found.");
        }
        Project updatedProject = new Project(project.Id, name, project.CreatedAt);
        _projects.Remove(project);
        _projects.Add(updatedProject);
        return updatedProject;
    }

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
