using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Application.WorkItems.Commands.AssignWorkItem;
using TaskFlow.Application.WorkItems.Commands.ChangeWorkItemStatus;
using TaskFlow.Application.WorkItems.Commands.CreateWorkItem;
using TaskFlow.Application.WorkItems.Commands.UpdateWorkItem;
using TaskFlow.Application.WorkItems.Queries.GetWorkItemById;
using TaskFlow.Application.WorkItems.Queries.ListWorkItems;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WorkItemsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] Guid projectId,
        [FromQuery] WorkItemStatus? status,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListWorkItemsQuery(projectId, status), cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetWorkItemByIdQuery(id), cancellationToken);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateWorkItemRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new CreateWorkItemCommand(
                request.ProjectId,
                request.Title,
                request.Description,
                request.Priority,
                request.AssigneeEmail,
                request.DueDate),
            cancellationToken);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value }, new { id = result.Value })
            : BadRequest(new { error = result.Error });
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatus(
        Guid id,
        [FromBody] ChangeStatusRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ChangeWorkItemStatusCommand(id, request.Status), cancellationToken);
        return result.IsSuccess ? NoContent() : BadRequest(new { error = result.Error });
    }

    [HttpPatch("{id:guid}/assign")]
    public async Task<IActionResult> Assign(
        Guid id,
        [FromBody] AssignRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AssignWorkItemCommand(id, request.Email), cancellationToken);
        return result.IsSuccess ? NoContent() : BadRequest(new { error = result.Error });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateWorkItemRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new UpdateWorkItemCommand(id, request.Title, request.Description, request.Priority, request.DueDate),
            cancellationToken);

        return result.IsSuccess ? NoContent() : BadRequest(new { error = result.Error });
    }

    public record CreateWorkItemRequest(
        Guid ProjectId,
        string Title,
        string? Description,
        WorkItemPriority Priority,
        string? AssigneeEmail,
        DateOnly? DueDate);

    public record ChangeStatusRequest(WorkItemStatus Status);
    public record AssignRequest(string Email);
    public record UpdateWorkItemRequest(string Title, string? Description, WorkItemPriority Priority, DateOnly? DueDate);
}
