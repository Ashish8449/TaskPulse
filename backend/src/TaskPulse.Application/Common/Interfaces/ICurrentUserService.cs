namespace TaskPulse.Application.Common.Interfaces;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    Guid? OrganizationId { get; }
    IReadOnlyList<string> Roles { get; }
    bool IsInRole(string role);
}
