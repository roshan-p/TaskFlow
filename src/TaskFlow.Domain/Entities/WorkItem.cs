using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Exceptions;
using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Domain.Entities;

public class WorkItem
{
    private static readonly IReadOnlyDictionary<WorkItemStatus, WorkItemStatus[]> AllowedTransitions =
        new Dictionary<WorkItemStatus, WorkItemStatus[]>
        {
            [WorkItemStatus.Backlog] = [WorkItemStatus.Todo, WorkItemStatus.Cancelled],
            [WorkItemStatus.Todo] = [WorkItemStatus.InProgress, WorkItemStatus.Backlog, WorkItemStatus.Cancelled],
            [WorkItemStatus.InProgress] = [WorkItemStatus.InReview, WorkItemStatus.Todo, WorkItemStatus.Cancelled],
            [WorkItemStatus.InReview] = [WorkItemStatus.Done, WorkItemStatus.InProgress, WorkItemStatus.Cancelled],
            [WorkItemStatus.Done] = [WorkItemStatus.Cancelled],
            [WorkItemStatus.Cancelled] = [WorkItemStatus.Backlog, WorkItemStatus.Todo]
        };

    public Guid Id { get; private set; }
    public Guid ProjectId { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public WorkItemStatus Status { get; private set; }
    public WorkItemPriority Priority { get; private set; }
    public EmailAddress? AssigneeEmail { get; private set; }
    public DateOnly? DueDate { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }

    public Project? Project { get; private set; }

    private WorkItem() { }

    public static WorkItem Create(
        Guid projectId,
        string title,
        string? description,
        WorkItemPriority priority,
        EmailAddress? assigneeEmail = null,
        DateOnly? dueDate = null,
        DateTime? createdAtUtc = null)
    {
        if (projectId == Guid.Empty)
        {
            throw new DomainException("Project id is required.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Work item title is required.");
        }

        return new WorkItem
        {
            Id = Guid.NewGuid(),
            ProjectId = projectId,
            Title = title.Trim(),
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
            Status = WorkItemStatus.Backlog,
            Priority = priority,
            AssigneeEmail = assigneeEmail,
            DueDate = dueDate,
            CreatedAtUtc = createdAtUtc ?? DateTime.UtcNow
        };
    }

    public void ChangeStatus(WorkItemStatus newStatus)
    {
        if (Status == newStatus)
        {
            return;
        }

        if (!AllowedTransitions[Status].Contains(newStatus))
        {
            throw new DomainException($"Cannot transition work item from {Status} to {newStatus}.");
        }

        Status = newStatus;

        if (newStatus == WorkItemStatus.Done)
        {
            CompletedAtUtc = DateTime.UtcNow;
        }
        else if (CompletedAtUtc is not null)
        {
            CompletedAtUtc = null;
        }
    }

    public void Assign(EmailAddress email) => AssigneeEmail = email;

    public void Unassign() => AssigneeEmail = null;

    public void UpdateDetails(string title, string? description, WorkItemPriority priority, DateOnly? dueDate)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Work item title is required.");
        }

        Title = title.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        Priority = priority;
        DueDate = dueDate;
    }
}
