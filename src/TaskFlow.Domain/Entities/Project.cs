namespace TaskFlow.Domain.Entities;

public class Project
{
    public Guid Id { get; private set; }
    public Guid TeamId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    public Team? Team { get; private set; }

    private Project() { }

    public static Project Create(Guid teamId, string name, string? description, DateTime? createdAtUtc = null)
    {
        if (teamId == Guid.Empty)
        {
            throw new Exceptions.DomainException("Team id is required.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new Exceptions.DomainException("Project name is required.");
        }

        return new Project
        {
            Id = Guid.NewGuid(),
            TeamId = teamId,
            Name = name.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            CreatedAtUtc = createdAtUtc ?? DateTime.UtcNow
        };
    }
}
