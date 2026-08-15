using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.WorkItems.Commands.UpdateWorkItem;

public record UpdateWorkItemCommand(
    Guid Id,
    string Title,
    string? Description,
    WorkItemPriority Priority,
    DateOnly? DueDate) : IRequest<Result>;

public class UpdateWorkItemCommandValidator : AbstractValidator<UpdateWorkItemCommand>
{
    public UpdateWorkItemCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Description).MaximumLength(4000).When(x => x.Description is not null);
        RuleFor(x => x.Priority).IsInEnum();
    }
}

public class UpdateWorkItemCommandHandler(ITaskFlowDbContext context) : IRequestHandler<UpdateWorkItemCommand, Result>
{
    public async Task<Result> Handle(UpdateWorkItemCommand request, CancellationToken cancellationToken)
    {
        var workItem = await context.WorkItems
            .FirstOrDefaultAsync(w => w.Id == request.Id, cancellationToken);

        if (workItem is null)
        {
            return Result.Failure($"Work item '{request.Id}' was not found.");
        }

        try
        {
            workItem.UpdateDetails(request.Title, request.Description, request.Priority, request.DueDate);
        }
        catch (Domain.Exceptions.DomainException ex)
        {
            return Result.Failure(ex.Message);
        }

        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
