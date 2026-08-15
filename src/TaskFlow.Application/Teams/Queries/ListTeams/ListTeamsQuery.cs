using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.Mappings;

namespace TaskFlow.Application.Teams.Queries.ListTeams;

public record ListTeamsQuery : IRequest<Result<IReadOnlyList<TeamDto>>>;

public class ListTeamsQueryHandler(ITaskFlowDbContext context) : IRequestHandler<ListTeamsQuery, Result<IReadOnlyList<TeamDto>>>
{
    public async Task<Result<IReadOnlyList<TeamDto>>> Handle(ListTeamsQuery request, CancellationToken cancellationToken)
    {
        var teams = await context.Teams
            .AsNoTracking()
            .OrderBy(t => t.Name)
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<TeamDto>>(teams.Select(t => t.ToDto()).ToList());
    }
}
