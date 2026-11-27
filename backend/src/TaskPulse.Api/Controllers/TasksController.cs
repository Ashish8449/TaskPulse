using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskPulse.Application.Tasks.Commands.AssignTask;
using TaskPulse.Application.Tasks.Commands.CreateTask;
using TaskPulse.Application.Tasks.Commands.DeleteTask;
using TaskPulse.Application.Tasks.Commands.UpdateTask;
using TaskPulse.Application.Tasks.Commands.UpdateTaskStatus;
using TaskPulse.Application.Tasks.Dtos;
using TaskPulse.Application.Tasks.Queries.GetTaskById;
using TaskPulse.Application.Tasks.Queries.GetTasksByProject;
using TaskPulse.Domain.Enums;

namespace TaskPulse.Api.Controllers;

public record CreateTaskRequest(string Title, string Description, TaskPriority Priority, Guid? AssigneeId, DateTime? DueDateUtc);
public record UpdateTaskRequest(string Title, string Description, TaskPriority Priority, DateTime? DueDateUtc);
public record UpdateTaskStatusRequest(BoardTaskStatus Status);
public record AssignTaskRequest(Guid? AssigneeId);

[ApiController]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ISender _sender;

    public TasksController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("api/projects/{projectId:guid}/tasks")]
    public async Task<ActionResult<List<BoardTaskDto>>> GetByProject(Guid projectId, CancellationToken ct) =>
        Ok(await _sender.Send(new GetTasksByProjectQuery(projectId), ct));

    [HttpGet("api/tasks/{id:guid}")]
    public async Task<ActionResult<BoardTaskDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await _sender.Send(new GetTaskByIdQuery(id), ct));

    [HttpPost("api/projects/{projectId:guid}/tasks")]
    public async Task<ActionResult<BoardTaskDto>> Create(Guid projectId, CreateTaskRequest request, CancellationToken ct)
    {
        var result = await _sender.Send(
            new CreateTaskCommand(projectId, request.Title, request.Description, request.Priority, request.AssigneeId, request.DueDateUtc),
            ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("api/tasks/{id:guid}")]
    public async Task<ActionResult<BoardTaskDto>> Update(Guid id, UpdateTaskRequest request, CancellationToken ct) =>
        Ok(await _sender.Send(new UpdateTaskCommand(id, request.Title, request.Description, request.Priority, request.DueDateUtc), ct));

    [HttpPatch("api/tasks/{id:guid}/status")]
    public async Task<ActionResult<BoardTaskDto>> UpdateStatus(Guid id, UpdateTaskStatusRequest request, CancellationToken ct) =>
        Ok(await _sender.Send(new UpdateTaskStatusCommand(id, request.Status), ct));

    [HttpPatch("api/tasks/{id:guid}/assign")]
    public async Task<ActionResult<BoardTaskDto>> Assign(Guid id, AssignTaskRequest request, CancellationToken ct) =>
        Ok(await _sender.Send(new AssignTaskCommand(id, request.AssigneeId), ct));

    [HttpDelete("api/tasks/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _sender.Send(new DeleteTaskCommand(id), ct);
        return NoContent();
    }
}
