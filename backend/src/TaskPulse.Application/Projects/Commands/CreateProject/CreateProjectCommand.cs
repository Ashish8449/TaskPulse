using MediatR;
using TaskPulse.Application.Projects.Dtos;

namespace TaskPulse.Application.Projects.Commands.CreateProject;

public record CreateProjectCommand(string Name, string Description) : IRequest<ProjectDto>;
