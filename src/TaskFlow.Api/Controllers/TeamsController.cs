using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.Teams.Commands.CreateTeam;
using TaskFlow.Application.Teams.Queries.GetTeamById;
using TaskFlow.Application.Teams.Queries.ListTeams;

namespace TaskFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeamsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTeamsQuery(), cancellationToken);
        return Ok(result.Value);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTeamByIdQuery(id), cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTeamRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateTeamCommand(request.Name), cancellationToken);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value }, new { id = result.Value })
            : BadRequest(new { error = result.Error });
    }

    public record CreateTeamRequest(string Name);
}
