using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskPulse.Application.Common.Exceptions;
using TaskPulse.Application.Common.Interfaces;
using TaskPulse.Domain.Entities;

namespace TaskPulse.Application.Projects.Commands.DeleteProject;

public class DeleteProjectCommandHandler : IRequestHandler<DeleteProjectCommand>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public DeleteProjectCommandHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task Handle(DeleteProjectCommand request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUserService.OrganizationId
            ?? throw new AuthenticationException("Not authenticated.");

        var project = await _context.Projects
            .Where(p => p.Id == request.ProjectId && p.OrganizationId == organizationId)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(Project), request.ProjectId);

        var tasks = await _context.BoardTasks
            .Where(t => t.ProjectId == project.Id)
            .ToListAsync(cancellationToken);
        _context.BoardTasks.RemoveRange(tasks);
        _context.Projects.Remove(project);

        await _context.SaveChangesAsync(cancellationToken);
    }
}
