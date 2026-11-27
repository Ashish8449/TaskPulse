using MediatR;
using TaskPulse.Application.Tasks.Dtos;
using TaskPulse.Domain.Enums;

namespace TaskPulse.Application.Tasks.Commands.CreateTask;

public record CreateTaskCommand(
    Guid ProjectId,
    string Title,
    string Description,
    TaskPriority Priority,
    Guid? AssigneeId,
    DateTime? DueDateUtc) : IRequest<BoardTaskDto>;
