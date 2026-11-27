using MediatR;
using TaskPulse.Application.Common.Exceptions;
using TaskPulse.Application.Common.Interfaces;
using TaskPulse.Application.Users.Dtos;

namespace TaskPulse.Application.Users.Queries.GetOrganizationUsers;

public class GetOrganizationUsersQueryHandler : IRequestHandler<GetOrganizationUsersQuery, List<UserDto>>
{
    private readonly IIdentityService _identityService;
    private readonly ICurrentUserService _currentUserService;

    public GetOrganizationUsersQueryHandler(IIdentityService identityService, ICurrentUserService currentUserService)
    {
        _identityService = identityService;
        _currentUserService = currentUserService;
    }

    public async Task<List<UserDto>> Handle(GetOrganizationUsersQuery request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUserService.OrganizationId
            ?? throw new AuthenticationException("Not authenticated.");

        var users = await _identityService.GetUsersByOrganizationAsync(organizationId);

        var result = new List<UserDto>();
        foreach (var user in users)
        {
            var roles = await _identityService.GetRolesAsync(user);
            result.Add(new UserDto(user.Id, user.Email!, user.FullName, roles.ToArray()));
        }

        return result;
    }
}
