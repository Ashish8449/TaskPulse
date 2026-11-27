using TaskPulse.Domain.Enums;

namespace TaskPulse.Application.Tasks.Dtos;

public record BoardTaskDto(
    Guid Id,
    Guid ProjectId,
    string Title,
    string Description,
    BoardTaskStatus Status,
    TaskPriority Priority,
    Guid? AssigneeId,
    string? AssigneeName,
    DateTime? DueDateUtc,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);
