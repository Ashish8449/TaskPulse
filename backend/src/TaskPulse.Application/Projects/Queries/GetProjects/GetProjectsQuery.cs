using MediatR;
using TaskPulse.Application.Projects.Dtos;

namespace TaskPulse.Application.Projects.Queries.GetProjects;

public record GetProjectsQuery : IRequest<List<ProjectDto>>;
