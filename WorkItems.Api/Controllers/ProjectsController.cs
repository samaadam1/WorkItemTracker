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
