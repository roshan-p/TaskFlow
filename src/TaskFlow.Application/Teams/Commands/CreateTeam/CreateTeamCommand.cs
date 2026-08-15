using FluentValidation;
using MediatR;
using TaskFlow.Application.Common;
using TaskFlow.Application.Interfaces;
using TaskFlow.Application.Mappings;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Teams.Commands.CreateTeam;

public record CreateTeamCommand(string Name) : IRequest<Result<Guid>>;

public class CreateTeamCommandValidator : AbstractValidator<CreateTeamCommand>
{
    public CreateTeamCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

public class CreateTeamCommandHandler(ITaskFlowDbContext context) : IRequestHandler<CreateTeamCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateTeamCommand request, CancellationToken cancellationToken)
    {
        var team = Team.Create(request.Name);
        context.Teams.Add(team);
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success(team.Id);
    }
}
