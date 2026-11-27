using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskPulse.Application.Common.Exceptions;
using TaskPulse.Application.Common.Interfaces;
using TaskPulse.Application.Common.Mappings;
using TaskPulse.Application.Tasks.Dtos;
using TaskPulse.Domain.Entities;

namespace TaskPulse.Application.Tasks.Commands.AssignTask;

public class AssignTaskCommandHandler : IRequestHandler<AssignTaskCommand, BoardTaskDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IRealtimeNotifier _realtimeNotifier;

    public AssignTaskCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        IRealtimeNotifier realtimeNotifier)
    {
        _context = context;
        _currentUserService = currentUserService;
        _realtimeNotifier = realtimeNotifier;
    }

    public async Task<BoardTaskDto> Handle(AssignTaskCommand request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUserService.OrganizationId
            ?? throw new AuthenticationException("Not authenticated.");

        var task = await _context.BoardTasks
            .Where(t => t.Id == request.TaskId && t.OrganizationId == organizationId)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(BoardTask), request.TaskId);

        if (request.AssigneeId.HasValue)
        {
            var assigneeInOrg = await _context.Users
                .AnyAsync(u => u.Id == request.AssigneeId.Value && u.OrganizationId == organizationId, cancellationToken);

            if (!assigneeInOrg)
            {
                throw new NotFoundException(nameof(ApplicationUser), request.AssigneeId.Value);
            }
        }

        task.AssigneeId = request.AssigneeId;
        task.UpdatedAtUtc = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        var dto = await task.ToDtoAsync(_context, cancellationToken);
        await _realtimeNotifier.TaskUpdatedAsync(task.ProjectId, dto);

        return dto;
    }
}
