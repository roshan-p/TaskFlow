using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Application.WorkItems.Commands.CreateWorkItem;

public record CreateWorkItemCommand(
    Guid ProjectId,
    string Title,
    string? Description,
    WorkItemPriority Priority,
    string? AssigneeEmail,
    DateOnly? DueDate) : IRequest<Result<Guid>>;

public class CreateWorkItemCommandValidator : AbstractValidator<CreateWorkItemCommand>
{
    public CreateWorkItemCommandValidator()
    {
        RuleFor(x => x.ProjectId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Description).MaximumLength(4000).When(x => x.Description is not null);
        RuleFor(x => x.Priority).IsInEnum();
        RuleFor(x => x.AssigneeEmail).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.AssigneeEmail));
    }
}

public class CreateWorkItemCommandHandler(ITaskFlowDbContext context) : IRequestHandler<CreateWorkItemCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateWorkItemCommand request, CancellationToken cancellationToken)
    {
        var projectExists = await context.Projects.AnyAsync(p => p.Id == request.ProjectId, cancellationToken);
        if (!projectExists)
        {
            return Result.Failure<Guid>($"Project '{request.ProjectId}' was not found.");
        }

        EmailAddress? assignee = null;
        if (!string.IsNullOrWhiteSpace(request.AssigneeEmail))
        {
            try
            {
                assignee = EmailAddress.Create(request.AssigneeEmail);
            }
            catch (Domain.Exceptions.DomainException ex)
            {
                return Result.Failure<Guid>(ex.Message);
            }
        }

        var workItem = WorkItem.Create(
            request.ProjectId,
            request.Title,
            request.Description,
            request.Priority,
            assignee,
            request.DueDate);

        context.WorkItems.Add(workItem);
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success(workItem.Id);
    }
}
