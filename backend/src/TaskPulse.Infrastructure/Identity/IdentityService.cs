using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskPulse.Application.Common.Interfaces;
using TaskPulse.Domain.Entities;
using TaskPulse.Infrastructure.Persistence;

namespace TaskPulse.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly ApplicationDbContext _dbContext;

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        ApplicationDbContext dbContext)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _dbContext = dbContext;
    }

    public async Task<ApplicationUser?> FindByEmailAsync(string email) =>
        await _userManager.FindByEmailAsync(email.Trim().ToLowerInvariant());

    public async Task<ApplicationUser?> FindByIdAsync(Guid id) =>
        await _userManager.FindByIdAsync(id.ToString());

    public async Task<List<ApplicationUser>> GetUsersByOrganizationAsync(Guid organizationId) =>
        await _dbContext.Users
            .Where(u => u.OrganizationId == organizationId)
            .OrderBy(u => u.FullName)
            .ToListAsync();

    public async Task<IList<string>> GetRolesAsync(ApplicationUser user) =>
        await _userManager.GetRolesAsync(user);

    public async Task<bool> CheckPasswordAsync(ApplicationUser user, string password) =>
        await _userManager.CheckPasswordAsync(user, password);

    public async Task<(IdentityResultDto Result, ApplicationUser? User)> CreateUserAsync(
        string email, string fullName, string password, Guid organizationId, string role)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();

        var user = new ApplicationUser
        {
            UserName = normalizedEmail,
            Email = normalizedEmail,
            FullName = fullName,
            OrganizationId = organizationId,
        };

        var createResult = await _userManager.CreateAsync(user, password);
        if (!createResult.Succeeded)
        {
            return (ToDto(createResult), null);
        }

        await EnsureRoleExistsAsync(role);
        var roleResult = await _userManager.AddToRoleAsync(user, role);
        if (!roleResult.Succeeded)
        {
            return (ToDto(roleResult), null);
        }

        return (new IdentityResultDto(true, Array.Empty<string>()), user);
    }

    public async Task<IdentityResultDto> AddToRoleAsync(ApplicationUser user, string role)
    {
        await EnsureRoleExistsAsync(role);
        var result = await _userManager.AddToRoleAsync(user, role);
        return ToDto(result);
    }

    private async Task EnsureRoleExistsAsync(string role)
    {
        if (!await _roleManager.RoleExistsAsync(role))
        {
            await _roleManager.CreateAsync(new IdentityRole<Guid>(role));
        }
    }

    private static IdentityResultDto ToDto(IdentityResult result) =>
        new(result.Succeeded, result.Errors.Select(e => e.Description));
}
