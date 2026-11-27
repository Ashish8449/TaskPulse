using MediatR;
using TaskPulse.Application.Projects.Dtos;

namespace TaskPulse.Application.Projects.Commands.UpdateProject;

public record UpdateProjectCommand(Guid ProjectId, string Name, string Description) : IRequest<ProjectDto>;
