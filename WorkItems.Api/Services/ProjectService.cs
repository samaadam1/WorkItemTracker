namespace WorkItemTracker.Api.Services;

using WorkItemTracker.Api.Models;
using WorkItems.Api.Data;

public class ProjectService : IProjectService
{

    //private readonly List<Project> _projects = SampleData.Projects;
    private readonly List<Project> _projects = new();
    private int _nextId = 1;

    public ProjectService()
    {
    }

    public Project Add(String name)
    {
        int newId = _nextId++;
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

    public bool DeleteProject(int id)
    {
        Project? project = FindById(id);
        if (project == null)
        {
            return false;
        }
        _projects.Remove(project);
        return true;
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
