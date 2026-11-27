using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskPulse.Application.Common.Exceptions;
using TaskPulse.Application.Common.Interfaces;
using TaskPulse.Domain.Entities;

namespace TaskPulse.Application.Tasks.Commands.DeleteTask;

public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IRealtimeNotifier _realtimeNotifier;

    public DeleteTaskCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        IRealtimeNotifier realtimeNotifier)
    {
        _context = context;
        _currentUserService = currentUserService;
        _realtimeNotifier = realtimeNotifier;
    }

    public async Task Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUserService.OrganizationId
            ?? throw new AuthenticationException("Not authenticated.");

        var task = await _context.BoardTasks
            .Where(t => t.Id == request.TaskId && t.OrganizationId == organizationId)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(BoardTask), request.TaskId);

        var projectId = task.ProjectId;

        _context.BoardTasks.Remove(task);
        await _context.SaveChangesAsync(cancellationToken);

        await _realtimeNotifier.TaskDeletedAsync(projectId, request.TaskId);
    }
}
