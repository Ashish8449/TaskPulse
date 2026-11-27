using MediatR;
using TaskPulse.Application.Tasks.Dtos;

namespace TaskPulse.Application.Tasks.Queries.GetTasksByProject;

public record GetTasksByProjectQuery(Guid ProjectId) : IRequest<List<BoardTaskDto>>;
