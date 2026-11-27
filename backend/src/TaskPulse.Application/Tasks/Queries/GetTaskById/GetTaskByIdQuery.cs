using MediatR;
using TaskPulse.Application.Tasks.Dtos;

namespace TaskPulse.Application.Tasks.Queries.GetTaskById;

public record GetTaskByIdQuery(Guid TaskId) : IRequest<BoardTaskDto>;
