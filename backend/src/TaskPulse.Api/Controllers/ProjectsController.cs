using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskPulse.Application.Projects.Commands.CreateProject;
using TaskPulse.Application.Projects.Commands.DeleteProject;
using TaskPulse.Application.Projects.Commands.UpdateProject;
using TaskPulse.Application.Projects.Dtos;
using TaskPulse.Application.Projects.Queries.GetProjectById;
using TaskPulse.Application.Projects.Queries.GetProjects;
using TaskPulse.Domain.Enums;

namespace TaskPulse.Api.Controllers;

public record CreateProjectRequest(string Name, string Description);
public record UpdateProjectRequest(string Name, string Description);

[ApiController]
[Authorize]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly ISender _sender;

    public ProjectsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<ActionResult<List<ProjectDto>>> GetAll(CancellationToken ct) =>
        Ok(await _sender.Send(new GetProjectsQuery(), ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProjectDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await _sender.Send(new GetProjectByIdQuery(id), ct));

    [HttpPost]
    public async Task<ActionResult<ProjectDto>> Create(CreateProjectRequest request, CancellationToken ct)
    {
        var result = await _sender.Send(new CreateProjectCommand(request.Name, request.Description), ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProjectDto>> Update(Guid id, UpdateProjectRequest request, CancellationToken ct) =>
        Ok(await _sender.Send(new UpdateProjectCommand(id, request.Name, request.Description), ct));

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _sender.Send(new DeleteProjectCommand(id), ct);
        return NoContent();
    }
}
