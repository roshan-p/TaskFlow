using TaskFlow.Application.DTOs;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Mappings;

public static class MappingExtensions
{
    public static TeamDto ToDto(this Team team) =>
        new(team.Id, team.Name, team.CreatedAtUtc);

    public static ProjectDto ToDto(this Project project) =>
        new(project.Id, project.TeamId, project.Name, project.Description, project.CreatedAtUtc);

    public static WorkItemDto ToDto(this WorkItem workItem) =>
        new(
            workItem.Id,
            workItem.ProjectId,
            workItem.Title,
            workItem.Description,
            workItem.Status.ToString(),
            workItem.Priority.ToString(),
            workItem.AssigneeEmail?.Value,
            workItem.DueDate,
            workItem.CreatedAtUtc,
            workItem.CompletedAtUtc);
}
