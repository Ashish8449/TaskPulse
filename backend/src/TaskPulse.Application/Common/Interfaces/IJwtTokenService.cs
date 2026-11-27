using TaskPulse.Domain.Entities;

namespace TaskPulse.Application.Common.Interfaces;

public record GeneratedToken(string Token, DateTime ExpiresAtUtc);

public interface IJwtTokenService
{
    GeneratedToken GenerateAccessToken(ApplicationUser user, IEnumerable<string> roles);
    (string RawToken, string TokenHash, DateTime ExpiresAtUtc) GenerateRefreshToken();
    string HashToken(string rawToken);
}
