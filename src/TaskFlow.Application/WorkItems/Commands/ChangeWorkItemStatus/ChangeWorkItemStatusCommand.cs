using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.WorkItems.Commands.ChangeWorkItemStatus;

public record ChangeWorkItemStatusCommand(Guid Id, WorkItemStatus Status) : IRequest<Result>;

public class ChangeWorkItemStatusCommandValidator : AbstractValidator<ChangeWorkItemStatusCommand>
{
    public ChangeWorkItemStatusCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Status).IsInEnum();
    }
}

public class ChangeWorkItemStatusCommandHandler(ITaskFlowDbContext context)
    : IRequestHandler<ChangeWorkItemStatusCommand, Result>
{
    public async Task<Result> Handle(ChangeWorkItemStatusCommand request, CancellationToken cancellationToken)
    {
        var workItem = await context.WorkItems
            .FirstOrDefaultAsync(w => w.Id == request.Id, cancellationToken);

        if (workItem is null)
        {
            return Result.Failure($"Work item '{request.Id}' was not found.");
        }

        try
        {
            workItem.ChangeStatus(request.Status);
        }
        catch (Domain.Exceptions.DomainException ex)
        {
            return Result.Failure(ex.Message);
        }

        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
