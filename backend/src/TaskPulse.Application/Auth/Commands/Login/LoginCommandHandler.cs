using MediatR;
using TaskPulse.Application.Auth.Dtos;
using TaskPulse.Application.Common.Exceptions;
using TaskPulse.Application.Common.Interfaces;
using TaskPulse.Domain.Entities;

namespace TaskPulse.Application.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, AuthResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IIdentityService _identityService;
    private readonly IJwtTokenService _jwtTokenService;

    public LoginCommandHandler(
        IApplicationDbContext context,
        IIdentityService identityService,
        IJwtTokenService jwtTokenService)
    {
        _context = context;
        _identityService = identityService;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await _identityService.FindByEmailAsync(request.Email);
        if (user is null || !await _identityService.CheckPasswordAsync(user, request.Password))
        {
            throw new AuthenticationException("Invalid email or password.");
        }

        var roles = await _identityService.GetRolesAsync(user);

        var accessToken = _jwtTokenService.GenerateAccessToken(user, roles);
        var (rawRefreshToken, refreshTokenHash, refreshExpiresAtUtc) = _jwtTokenService.GenerateRefreshToken();

        _context.RefreshTokens.Add(new TaskPulse.Domain.Entities.RefreshToken
        {
            UserId = user.Id,
            TokenHash = refreshTokenHash,
            ExpiresAtUtc = refreshExpiresAtUtc,
        });

        await _context.SaveChangesAsync(cancellationToken);

        return new AuthResponse(
            user.Id,
            user.Email!,
            user.FullName,
            user.OrganizationId,
            roles.ToArray(),
            accessToken.Token,
            accessToken.ExpiresAtUtc,
            rawRefreshToken,
            refreshExpiresAtUtc);
    }
}
