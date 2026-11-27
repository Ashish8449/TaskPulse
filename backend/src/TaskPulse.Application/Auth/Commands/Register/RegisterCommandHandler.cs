using MediatR;
using TaskPulse.Application.Auth.Dtos;
using TaskPulse.Application.Common.Exceptions;
using TaskPulse.Application.Common.Interfaces;
using TaskPulse.Domain.Entities;
using TaskPulse.Domain.Enums;

namespace TaskPulse.Application.Auth.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IIdentityService _identityService;
    private readonly IJwtTokenService _jwtTokenService;

    public RegisterCommandHandler(
        IApplicationDbContext context,
        IIdentityService identityService,
        IJwtTokenService jwtTokenService)
    {
        _context = context;
        _identityService = identityService;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var existing = await _identityService.FindByEmailAsync(request.Email);
        if (existing is not null)
        {
            throw new IdentityOperationException(new[] { "An account with this email already exists." });
        }

        var organization = new Organization
        {
            Name = request.OrganizationName,
            Slug = Slugify(request.OrganizationName),
        };
        _context.Organizations.Add(organization);

        var (result, user) = await _identityService.CreateUserAsync(
            request.Email, request.FullName, request.Password, organization.Id, Roles.Admin);

        if (!result.Succeeded || user is null)
        {
            throw new IdentityOperationException(result.Errors);
        }

        var accessToken = _jwtTokenService.GenerateAccessToken(user, new[] { Roles.Admin });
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
            organization.Id,
            new[] { Roles.Admin },
            accessToken.Token,
            accessToken.ExpiresAtUtc,
            rawRefreshToken,
            refreshExpiresAtUtc);
    }

    private static string Slugify(string value)
    {
        var slug = value.Trim().ToLowerInvariant().Replace(" ", "-");
        return $"{slug}-{Guid.NewGuid().ToString("N")[..6]}";
    }
}
