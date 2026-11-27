using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskPulse.Application.Common.Exceptions;
using TaskPulse.Application.Common.Interfaces;
using TaskPulse.Application.Common.Mappings;
using TaskPulse.Application.Tasks.Dtos;
using TaskPulse.Domain.Entities;

namespace TaskPulse.Application.Tasks.Commands.CreateTask;

public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, BoardTaskDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;
    private readonly IRealtimeNotifier _realtimeNotifier;

    public CreateTaskCommandHandler(
        IApplicationDbContext context,
        ICurrentUserService currentUserService,
        IRealtimeNotifier realtimeNotifier)
    {
        _context = context;
        _currentUserService = currentUserService;
        _realtimeNotifier = realtimeNotifier;
    }

    public async Task<BoardTaskDto> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUserService.OrganizationId
            ?? throw new AuthenticationException("Not authenticated.");

        var projectExists = await _context.Projects
            .AnyAsync(p => p.Id == request.ProjectId && p.OrganizationId == organizationId, cancellationToken);

        if (!projectExists)
        {
            throw new NotFoundException(nameof(Project), request.ProjectId);
        }

        var task = new BoardTask
        {
            OrganizationId = organizationId,
            ProjectId = request.ProjectId,
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            AssigneeId = request.AssigneeId,
            DueDateUtc = request.DueDateUtc,
        };

        _context.BoardTasks.Add(task);
        await _context.SaveChangesAsync(cancellationToken);

        var dto = await task.ToDtoAsync(_context, cancellationToken);
        await _realtimeNotifier.TaskCreatedAsync(task.ProjectId, dto);

        return dto;
    }
}
