using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskPulse.Application.Auth.Dtos;
using TaskPulse.Application.Common.Exceptions;
using TaskPulse.Application.Common.Interfaces;

namespace TaskPulse.Application.Auth.Queries.GetCurrentUser;

public class GetCurrentUserQueryHandler : IRequestHandler<GetCurrentUserQuery, CurrentUserDto>
{
    private readonly ICurrentUserService _currentUserService;
    private readonly IIdentityService _identityService;
    private readonly IApplicationDbContext _context;

    public GetCurrentUserQueryHandler(
        ICurrentUserService currentUserService,
        IIdentityService identityService,
        IApplicationDbContext context)
    {
        _currentUserService = currentUserService;
        _identityService = identityService;
        _context = context;
    }

    public async Task<CurrentUserDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        if (_currentUserService.UserId is null)
        {
            throw new AuthenticationException("Not authenticated.");
        }

        var user = await _identityService.FindByIdAsync(_currentUserService.UserId.Value)
            ?? throw new NotFoundException(nameof(Domain.Entities.ApplicationUser), _currentUserService.UserId.Value);

        var roles = await _identityService.GetRolesAsync(user);

        var organizationName = await _context.Organizations
            .Where(o => o.Id == user.OrganizationId)
            .Select(o => o.Name)
            .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        return new CurrentUserDto(
            user.Id,
            user.Email!,
            user.FullName,
            user.OrganizationId,
            organizationName,
            roles.ToArray());
    }
}
