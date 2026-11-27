using TaskPulse.Domain.Entities;

namespace TaskPulse.Application.Common.Interfaces;

public record IdentityResultDto(bool Succeeded, IEnumerable<string> Errors);

public interface IIdentityService
{
    Task<ApplicationUser?> FindByEmailAsync(string email);
    Task<ApplicationUser?> FindByIdAsync(Guid id);
    Task<List<ApplicationUser>> GetUsersByOrganizationAsync(Guid organizationId);
    Task<IList<string>> GetRolesAsync(ApplicationUser user);
    Task<bool> CheckPasswordAsync(ApplicationUser user, string password);

    Task<(IdentityResultDto Result, ApplicationUser? User)> CreateUserAsync(
        string email, string fullName, string password, Guid organizationId, string role);

    Task<IdentityResultDto> AddToRoleAsync(ApplicationUser user, string role);
}
