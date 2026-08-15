using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.ValueObjects;

namespace TaskFlow.Application.WorkItems.Commands.AssignWorkItem;

public record AssignWorkItemCommand(Guid Id, string Email) : IRequest<Result>;

public class AssignWorkItemCommandValidator : AbstractValidator<AssignWorkItemCommand>
{
    public AssignWorkItemCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
    }
}

public class AssignWorkItemCommandHandler(ITaskFlowDbContext context) : IRequestHandler<AssignWorkItemCommand, Result>
{
    public async Task<Result> Handle(AssignWorkItemCommand request, CancellationToken cancellationToken)
    {
        var workItem = await context.WorkItems
            .FirstOrDefaultAsync(w => w.Id == request.Id, cancellationToken);

        if (workItem is null)
        {
            return Result.Failure($"Work item '{request.Id}' was not found.");
        }

        try
        {
            workItem.Assign(EmailAddress.Create(request.Email));
        }
        catch (Domain.Exceptions.DomainException ex)
        {
            return Result.Failure(ex.Message);
        }

        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
