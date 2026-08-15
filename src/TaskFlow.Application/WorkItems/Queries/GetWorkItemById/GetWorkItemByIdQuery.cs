using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.Mappings;

namespace TaskFlow.Application.WorkItems.Queries.GetWorkItemById;

public record GetWorkItemByIdQuery(Guid Id) : IRequest<Result<WorkItemDto>>;

public class GetWorkItemByIdQueryValidator : AbstractValidator<GetWorkItemByIdQuery>
{
    public GetWorkItemByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class GetWorkItemByIdQueryHandler(ITaskFlowDbContext context) : IRequestHandler<GetWorkItemByIdQuery, Result<WorkItemDto>>
{
    public async Task<Result<WorkItemDto>> Handle(GetWorkItemByIdQuery request, CancellationToken cancellationToken)
    {
        var workItem = await context.WorkItems
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Id == request.Id, cancellationToken);

        return workItem is null
            ? Result.Failure<WorkItemDto>($"Work item '{request.Id}' was not found.")
            : Result.Success(workItem.ToDto());
    }
}
