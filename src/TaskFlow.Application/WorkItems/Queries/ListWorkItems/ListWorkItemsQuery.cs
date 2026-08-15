using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.Mappings;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.WorkItems.Queries.ListWorkItems;

public record ListWorkItemsQuery(Guid ProjectId, WorkItemStatus? Status) : IRequest<Result<IReadOnlyList<WorkItemDto>>>;

public class ListWorkItemsQueryValidator : AbstractValidator<ListWorkItemsQuery>
{
    public ListWorkItemsQueryValidator()
    {
        RuleFor(x => x.ProjectId).NotEmpty();
        RuleFor(x => x.Status).IsInEnum().When(x => x.Status.HasValue);
    }
}

public class ListWorkItemsQueryHandler(ITaskFlowDbContext context)
    : IRequestHandler<ListWorkItemsQuery, Result<IReadOnlyList<WorkItemDto>>>
{
    public async Task<Result<IReadOnlyList<WorkItemDto>>> Handle(
        ListWorkItemsQuery request,
        CancellationToken cancellationToken)
    {
        var projectExists = await context.Projects.AnyAsync(p => p.Id == request.ProjectId, cancellationToken);
        if (!projectExists)
        {
            return Result.Failure<IReadOnlyList<WorkItemDto>>($"Project '{request.ProjectId}' was not found.");
        }

        var query = context.WorkItems
            .AsNoTracking()
            .Where(w => w.ProjectId == request.ProjectId);

        if (request.Status.HasValue)
        {
            query = query.Where(w => w.Status == request.Status.Value);
        }

        var workItems = await query
            .OrderBy(w => w.CreatedAtUtc)
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<WorkItemDto>>(workItems.Select(w => w.ToDto()).ToList());
    }
}
