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

    public PagedResult<Project> GetAll(ProjectQuery? query)
    {
        query ??= new ProjectQuery();

        IEnumerable<Project> projects = _projects;
        if (!string.IsNullOrWhiteSpace(query.Name))
        {
            projects = projects.Where(p => p.Name.Contains(query.Name, StringComparison.OrdinalIgnoreCase));
        }
        if (!string.IsNullOrWhiteSpace(query.SortBy))
        {
            projects = SortBy(projects, query.SortBy);
        }

        // Count after filtering but before paging, so the client can show "page 2 of 6".
        int totalCount = projects.Count();

        return new PagedResult<Project>
        {
            Items = GetPage(projects, query.Page, query.PageSize).ToList(),
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }

    public IEnumerable<Project> GetPage(IEnumerable<Project> projects, int page, int pageSize)
    {
        var offset = (page - 1) * pageSize;
        var limit = pageSize;

        return projects.Skip(offset).Take(limit);
    }
    public IEnumerable<Project> SortBy(IEnumerable<Project> projects, string sortBy)
    {
        return sortBy.ToLower() switch
        {
            "name" => projects.OrderBy(p => p.Name),
            "createdat" => projects.OrderBy(p => p.CreatedAt),
            _ => projects
        };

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
