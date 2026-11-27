using MediatR;
using TaskPulse.Application.Tasks.Dtos;
using TaskPulse.Domain.Enums;

namespace TaskPulse.Application.Tasks.Commands.UpdateTaskStatus;

public record UpdateTaskStatusCommand(Guid TaskId, BoardTaskStatus Status) : IRequest<BoardTaskDto>;
