using System.ComponentModel.DataAnnotations;

namespace WorkItemTracker.Api.Models;

public class ProjectQuery
{
    public const int MaxPageSize = 100;

    // Filter by name
    public string? Name { get; set; }

    // "name" or "createdAt".
    public string SortBy { get; set; } = "createdAt";

    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, MaxPageSize)]
    public int PageSize { get; set; } = 2;

    // public int Offset { get; set; } = 0;

    // [Range(1, MaxPageSize)]
    // public int Limit { get; set; } = 2;
}
