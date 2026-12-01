namespace WorkItemTracker.Api.Models;

public class Project
{
    public const int MaxNameLength = 100;
    public int Id { get; }
    public string Name { get; }
    public DateTime CreatedAt { get; }

    public Project(int id, string name, DateTime createdAt)
    {
        name = (name ?? "").Trim();

        // if (name.Length == 0)
        // {
        //     throw new DomainException("Name is required.");
        // }

        // if (name.Length > MaxNameLength)
        // {
        //     throw new DomainException($"Name must be at most {MaxNameLength} characters.");
        // }

        // // Letters (from any language) and spaces only, so "1" or "###" is not a name.
        // if (!name.All(c => char.IsLetter(c) || c == ' '))
        // {
        //     throw new DomainException("Name can only contain letters and spaces.");
        // }

        Id = id;
        Name = name;
        CreatedAt = createdAt;
    }


}