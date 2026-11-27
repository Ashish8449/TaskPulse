using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskPulse.Application.Common.Exceptions;
using TaskPulse.Application.Common.Interfaces;
using TaskPulse.Application.Common.Mappings;
using TaskPulse.Application.Tasks.Dtos;
using TaskPulse.Domain.Entities;

namespace TaskPulse.Application.Tasks.Commands.UpdateTaskStatus;

public class UpdateTaskStatusCommandHandler : IRequestHandler<UpdateTaskStatusCommand, BoardTaskDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IRealtimeNotifier _realtimeNotifier;

    public UpdateTaskStatusCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        IRealtimeNotifier realtimeNotifier)
    {
        _context = context;
        _currentUserService = currentUserService;
        _realtimeNotifier = realtimeNotifier;
    }

    public async Task<BoardTaskDto> Handle(UpdateTaskStatusCommand request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUserService.OrganizationId
            ?? throw new AuthenticationException("Not authenticated.");

        var task = await _context.BoardTasks
            .Where(t => t.Id == request.TaskId && t.OrganizationId == organizationId)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(BoardTask), request.TaskId);

        task.Status = request.Status;
        task.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        var dto = await task.ToDtoAsync(_context, cancellationToken);
        await _realtimeNotifier.TaskUpdatedAsync(task.ProjectId, dto);

        return dto;
    }
}
