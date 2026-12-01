using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace WorkItemTracker.Api.Models;

public class CreateProjectRequest
{
    [Required]
    [DefaultValue("My Project")]
    [StringLength(Project.MaxNameLength)]
    public string Name { get; set; } = "";
}
