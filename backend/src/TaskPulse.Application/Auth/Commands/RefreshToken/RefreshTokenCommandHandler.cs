using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskPulse.Application.Auth.Dtos;
using TaskPulse.Application.Common.Exceptions;
using TaskPulse.Application.Common.Interfaces;
using TaskPulse.Domain.Entities;

namespace TaskPulse.Application.Auth.Commands.RefreshToken;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IIdentityService _identityService;
    private readonly IJwtTokenService _jwtTokenService;

    public RefreshTokenCommandHandler(
        IApplicationDbContext context,
        IIdentityService identityService,
        IJwtTokenService jwtTokenService)
    {
        _context = context;
        _identityService = identityService;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var incomingHash = _jwtTokenService.HashToken(request.RefreshToken);

        var existingToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(t => t.TokenHash == incomingHash, cancellationToken);

        if (existingToken is null || !existingToken.IsActive)
        {
            throw new AuthenticationException("Invalid or expired refresh token.");
        }

        var user = await _identityService.FindByIdAsync(existingToken.UserId)
            ?? throw new AuthenticationException("User no longer exists.");

        var roles = await _identityService.GetRolesAsync(user);

        var accessToken = _jwtTokenService.GenerateAccessToken(user, roles);
        var (rawRefreshToken, refreshTokenHash, refreshExpiresAtUtc) = _jwtTokenService.GenerateRefreshToken();

        existingToken.RevokedAtUtc = DateTime.UtcNow;
        existingToken.ReplacedByTokenHash = refreshTokenHash;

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
