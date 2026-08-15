using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common;
using TaskFlow.Application.DTOs;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.Mappings;

namespace TaskFlow.Application.Teams.Queries.GetTeamById;

public record GetTeamByIdQuery(Guid Id) : IRequest<Result<TeamDto>>;

public class GetTeamByIdQueryValidator : AbstractValidator<GetTeamByIdQuery>
{
    public GetTeamByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public class GetTeamByIdQueryHandler(ITaskFlowDbContext context) : IRequestHandler<GetTeamByIdQuery, Result<TeamDto>>
{
    public async Task<Result<TeamDto>> Handle(GetTeamByIdQuery request, CancellationToken cancellationToken)
    {
        var team = await context.Teams
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken);

        return team is null
            ? Result.Failure<TeamDto>($"Team '{request.Id}' was not found.")
            : Result.Success(team.ToDto());
    }
}
