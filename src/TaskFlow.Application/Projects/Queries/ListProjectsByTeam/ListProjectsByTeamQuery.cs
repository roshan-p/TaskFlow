using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.Mappings;

namespace TaskFlow.Application.Projects.Queries.ListProjectsByTeam;

public record ListProjectsByTeamQuery(Guid TeamId) : IRequest<Result<IReadOnlyList<ProjectDto>>>;

public class ListProjectsByTeamQueryValidator : AbstractValidator<ListProjectsByTeamQuery>
{
    public ListProjectsByTeamQueryValidator()
    {
        RuleFor(x => x.TeamId).NotEmpty();
    }
}

public class ListProjectsByTeamQueryHandler(ITaskFlowDbContext context)
    : IRequestHandler<ListProjectsByTeamQuery, Result<IReadOnlyList<ProjectDto>>>
{
    public async Task<Result<IReadOnlyList<ProjectDto>>> Handle(
        ListProjectsByTeamQuery request,
        CancellationToken cancellationToken)
    {
        var teamExists = await context.Teams.AnyAsync(t => t.Id == request.TeamId, cancellationToken);
        if (!teamExists)
        {
            return Result.Failure<IReadOnlyList<ProjectDto>>($"Team '{request.TeamId}' was not found.");
        }

        var projects = await context.Projects
            .AsNoTracking()
            .Where(p => p.TeamId == request.TeamId)
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<ProjectDto>>(projects.Select(p => p.ToDto()).ToList());
    }
}
