using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Projects.Commands.CreateProject;
using TaskFlow.Application.Projects.Queries.ListProjectsByTeam;

namespace TaskFlow.Api.Controllers;

[ApiController]
[Route("api/teams/{teamId:guid}/[controller]")]
public class ProjectsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ListByTeam(Guid teamId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListProjectsByTeamQuery(teamId), cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        Guid teamId,
        [FromBody] CreateProjectRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new CreateProjectCommand(teamId, request.Name, request.Description),
            cancellationToken);

        return result.IsSuccess
            ? Created($"/api/projects/{result.Value}", new { id = result.Value })
            : BadRequest(new { error = result.Error });
    }

    public record CreateProjectRequest(string Name, string? Description);
}
