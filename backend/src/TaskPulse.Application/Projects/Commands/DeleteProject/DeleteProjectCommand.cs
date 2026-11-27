using MediatR;

namespace TaskPulse.Application.Projects.Commands.DeleteProject;

public record DeleteProjectCommand(Guid ProjectId) : IRequest;
