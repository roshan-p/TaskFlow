namespace TaskFlow.Domain.Entities;

public class Team
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public DateTime CreatedAtUtc { get; private set; }

    private Team() { }

    public static Team Create(string name, DateTime? createdAtUtc = null)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new Exceptions.DomainException("Team name is required.");
        }

        return new Team
        {
            Id = Guid.NewGuid(),
            Name = name.Trim(),
            CreatedAtUtc = createdAtUtc ?? DateTime.UtcNow
        };
    }
}
