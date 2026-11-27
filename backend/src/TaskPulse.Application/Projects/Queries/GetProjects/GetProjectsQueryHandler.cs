using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskPulse.Application.Common.Exceptions;
using TaskPulse.Application.Common.Interfaces;
using TaskPulse.Application.Projects.Dtos;

namespace TaskPulse.Application.Projects.Queries.GetProjects;

public class GetProjectsQueryHandler : IRequestHandler<GetProjectsQuery, List<ProjectDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICurrentUserService _currentUserService;

    public GetProjectsQueryHandler(IApplicationDbContext context, ICurrentUserService currentUserService)
    {
        _context = context;
        _currentUserService = currentUserService;
    }

    public async Task<List<ProjectDto>> Handle(GetProjectsQuery request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUserService.OrganizationId
            ?? throw new AuthenticationException("Not authenticated.");

        return await _context.Projects
            .Where(p => p.OrganizationId == organizationId)
            .OrderByDescending(p => p.CreatedAtUtc)
            .Select(p => new ProjectDto(
                p.Id,
                p.Name,
                p.Description,
                p.Tasks.Count,
                p.CreatedAtUtc))
            .ToListAsync(cancellationToken);
    }
}
