using Microsoft.AspNetCore.Mvc;
using WorkItemTracker.Api.Models;
using WorkItemTracker.Api.Services;

namespace WorkItems.Api.Controllers;

[ApiController]
//[Route("[controller]")] 
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;

    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    [HttpPost()]
    public IActionResult Create(CreateProjectRequest request)
    {
        Project project = _projectService.Add(request.Name);
        // Location header: Get project with the new id, then print project body in the response body.
        return CreatedAtAction(nameof(Get), new { id = project.Id }, project);

    }

    [HttpGet()]
    public IActionResult GetAll()
    {
        if (_projectService == null)
        {
            return NotFound();
        }
        return Ok(_projectService.GetAll());
    }

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        Project? project = _projectService.FindById(id);
        if (project == null)
        {
            return NotFound();
        }
        return Ok(project);
    }

}
