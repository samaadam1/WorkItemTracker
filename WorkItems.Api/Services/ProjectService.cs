namespace WorkItemTracker.Api.Services;

using WorkItemTracker.Api.Models;
using WorkItems.Api.Data;

public class ProjectService : IProjectService
{


    private readonly Dictionary<int, Project> _projects = new();
    private int _nextId = 1;

    public ProjectService()
    {
    }

    public Project Add(String name)
    {
        int newId = _nextId++;
        Project project = new Project(newId, name, DateTime.UtcNow);
        _projects[newId] = project;
        return project;
    }

    public Project? UpdateProject(int id, String name)
    {
        Project? project = FindById(id);
        if (project == null)
        {
            return null;
        }
        Project updatedProject = new Project(project.Id, name, project.CreatedAt);
        _projects[id] = updatedProject;
        return updatedProject;
    }

    public bool DeleteProject(int id)
    {
        Project? project = FindById(id);
        if (project == null)
        {
            return false;
        }
        _projects.Remove(id);
        return true;
    }

    public PagedResult<Project> GetAll(ProjectQuery query)
    {
        IEnumerable<Project> projects = _projects.Values;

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
        List<Project> pagedProjects = GetPage(projects, query.Page, query.PageSize).ToList();

        return new PagedResult<Project>
        {
            Items = pagedProjects,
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
        // const createdat = nameof(Project.CreatedAt);


    }

    public Project? FindById(int id)
    {
        return _projects.GetValueOrDefault(id);
    }


}
