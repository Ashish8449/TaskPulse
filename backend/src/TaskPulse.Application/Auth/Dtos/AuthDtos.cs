namespace TaskPulse.Application.Auth.Dtos;

public record AuthResponse(
    Guid UserId,
    string Email,
    string FullName,
    Guid OrganizationId,
    IReadOnlyList<string> Roles,
    string AccessToken,
    DateTime AccessTokenExpiresAtUtc,
    string RefreshToken,
    DateTime RefreshTokenExpiresAtUtc);

public record CurrentUserDto(
    Guid UserId,
    string Email,
    string FullName,
    Guid OrganizationId,
    string OrganizationName,
    IReadOnlyList<string> Roles);
