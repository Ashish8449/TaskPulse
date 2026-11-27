using System.Security.Cryptography;
using MediatR;
using TaskPulse.Application.Common.Exceptions;
using TaskPulse.Application.Common.Interfaces;
using TaskPulse.Application.Users.Dtos;
using TaskPulse.Domain.Enums;

namespace TaskPulse.Application.Users.Commands.InviteUser;

public class InviteUserCommandHandler : IRequestHandler<InviteUserCommand, InviteUserResult>
{
    private readonly IIdentityService _identityService;
    private readonly ICurrentUserService _currentUserService;

    public InviteUserCommandHandler(IIdentityService identityService, ICurrentUserService currentUserService)
    {
        _identityService = identityService;
        _currentUserService = currentUserService;
    }

    public async Task<InviteUserResult> Handle(InviteUserCommand request, CancellationToken cancellationToken)
    {
        var organizationId = _currentUserService.OrganizationId
            ?? throw new AuthenticationException("Not authenticated.");

        var existing = await _identityService.FindByEmailAsync(request.Email);
        if (existing is not null)
        {
            throw new IdentityOperationException(new[] { "A user with this email already exists." });
        }

        var temporaryPassword = GenerateTemporaryPassword();

        var (result, user) = await _identityService.CreateUserAsync(
            request.Email, request.FullName, temporaryPassword, organizationId, Roles.Member);

        if (!result.Succeeded || user is null)
        {
            throw new IdentityOperationException(result.Errors);
        }

        var roles = await _identityService.GetRolesAsync(user);

        return new InviteUserResult(
            new UserDto(user.Id, user.Email!, user.FullName, roles.ToArray()),
            temporaryPassword);
    }

    private static string GenerateTemporaryPassword()
    {
        const string allowed = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789!@#$";
        var bytes = RandomNumberGenerator.GetBytes(12);
        var chars = bytes.Select(b => allowed[b % allowed.Length]).ToArray();
        return new string(chars);
    }
}
