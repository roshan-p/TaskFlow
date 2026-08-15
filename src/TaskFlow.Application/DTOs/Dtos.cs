namespace TaskFlow.Application.DTOs;

public record TeamDto(Guid Id, string Name, DateTime CreatedAtUtc);

public record ProjectDto(Guid Id, Guid TeamId, string Name, string? Description, DateTime CreatedAtUtc);

public record WorkItemDto(
    Guid Id,
    Guid ProjectId,
    string Title,
    string? Description,
    string Status,
    string Priority,
    string? AssigneeEmail,
    DateOnly? DueDate,
    DateTime CreatedAtUtc,
    DateTime? CompletedAtUtc);
