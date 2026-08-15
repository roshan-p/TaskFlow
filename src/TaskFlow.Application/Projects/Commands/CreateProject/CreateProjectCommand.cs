using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common;
using TaskFlow.Application.Interfaces;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Projects.Commands.CreateProject;

public record CreateProjectCommand(Guid TeamId, string Name, string? Description) : IRequest<Result<Guid>>;

public class CreateProjectCommandValidator : AbstractValidator<CreateProjectCommand>
{
    public CreateProjectCommandValidator()
    {
        RuleFor(x => x.TeamId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000).When(x => x.Description is not null);
    }
}

public class CreateProjectCommandHandler(ITaskFlowDbContext context) : IRequestHandler<CreateProjectCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(CreateProjectCommand request, CancellationToken cancellationToken)
    {
        var teamExists = await context.Teams.AnyAsync(t => t.Id == request.TeamId, cancellationToken);
        if (!teamExists)
        {
            return Result.Failure<Guid>($"Team '{request.TeamId}' was not found.");
        }

        var project = Project.Create(request.TeamId, request.Name, request.Description);
        context.Projects.Add(project);
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success(project.Id);
    }
}
