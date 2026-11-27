using MediatR;
using TaskPulse.Application.Projects.Dtos;

namespace TaskPulse.Application.Projects.Queries.GetProjectById;

public record GetProjectByIdQuery(Guid ProjectId) : IRequest<ProjectDto>;
