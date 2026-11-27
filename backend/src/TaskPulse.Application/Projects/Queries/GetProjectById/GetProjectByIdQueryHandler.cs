using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskPulse.Application.Common.Exceptions;
using TaskPulse.Application.Common.Interfaces;
using TaskPulse.Application.Projects.Dtos;
using TaskPulse.Domain.Entities;

namespace TaskPulse.Application.Projects.Queries.GetProjectById;

public class GetProjectByIdQueryHandler : IRequestHandler<GetProjectByIdQuery, ProjectDto>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetProjectByIdQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<ProjectDto> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUserService.OrganizationId
            ?? throw new AuthenticationException("Not authenticated.");

        var project = await _context.Projects
            .Where(p => p.Id == request.ProjectId && p.OrganizationId == organizationId)
            .Select(p => new ProjectDto(p.Id, p.Name, p.Description, p.Tasks.Count, p.CreatedAtUtc))
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw new NotFoundException(nameof(Project), request.ProjectId);

        return project;
    }
}
