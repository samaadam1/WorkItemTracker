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

    // HTTP method attribute for routing
    [HttpPost()]
    public IActionResult Create([FromBody] CreateProjectRequest request)
    {
        Project project = _projectService.Add(request.Name);
        // Location header: Get project with the new id, then print project body in the response body.
        return CreatedAtAction(nameof(Get), new { id = project.Id }, project);

    }

    [HttpPatch("{id}")]
    public IActionResult Update(int id, [FromBody] CreateProjectRequest request)
    {
        Project? project = _projectService.UpdateProject(id, request.Name);
        if (project == null)
        {
            return NotFound();
        }
        return Ok(project);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        bool deleted = _projectService.DeleteProject(id);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }

    [HttpGet()]
    public IActionResult GetAll([FromQuery] ProjectQuery query)
    {
        if (_projectService == null)
        {
            return NotFound();
        }
        return Ok(_projectService.GetAll(query));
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
