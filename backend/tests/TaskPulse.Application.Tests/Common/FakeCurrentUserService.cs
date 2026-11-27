using TaskPulse.Application.Common.Interfaces;

namespace TaskPulse.Application.Tests.Common;

public class FakeCurrentUserService : ICurrentUserService
{
    public Guid? UserId { get; set; } = Guid.NewGuid();
    public Guid? OrganizationId { get; set; } = Guid.NewGuid();
    public IReadOnlyList<string> Roles { get; set; } = new[] { "Admin" };

    public bool IsInRole(string role) => Roles.Contains(role);
}
