using MediatR;
using TaskPulse.Application.Tasks.Dtos;
using TaskPulse.Domain.Enums;

namespace TaskPulse.Application.Tasks.Commands.UpdateTask;

public record UpdateTaskCommand(
    Guid TaskId,
    string Title,
    string Description,
    TaskPriority Priority,
    DateTime? DueDateUtc) : IRequest<BoardTaskDto>;
