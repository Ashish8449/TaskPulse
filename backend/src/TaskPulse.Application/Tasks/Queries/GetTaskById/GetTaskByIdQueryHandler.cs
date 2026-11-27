using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskPulse.Application.Common.Exceptions;
using TaskPulse.Application.Common.Interfaces;
using TaskPulse.Application.Tasks.Dtos;
using TaskPulse.Domain.Entities;

namespace TaskPulse.Application.Tasks.Queries.GetTaskById;

public class GetTaskByIdQueryHandler : IRequestHandler<GetTaskByIdQuery, BoardTaskDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetTaskByIdQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<BoardTaskDto> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUserService.OrganizationId
            ?? throw new AuthenticationException("Not authenticated.");

        return await _context.BoardTasks
            .Where(t => t.Id == request.TaskId && t.OrganizationId == organizationId)
            .Select(t => new BoardTaskDto(
                t.Id,
                t.ProjectId,
                t.Title,
                t.Description,
                t.Status,
                t.Priority,
                t.AssigneeId,
                t.Assignee != null ? t.Assignee.FullName : null,
                t.DueDateUtc,
                t.CreatedAtUtc,
                t.UpdatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(BoardTask), request.TaskId);
    }
}
