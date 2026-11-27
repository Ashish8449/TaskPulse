using MediatR;
using TaskPulse.Application.Tasks.Dtos;

namespace TaskPulse.Application.Tasks.Commands.AssignTask;

public record AssignTaskCommand(Guid TaskId, Guid? AssigneeId) : IRequest<BoardTaskDto>;
