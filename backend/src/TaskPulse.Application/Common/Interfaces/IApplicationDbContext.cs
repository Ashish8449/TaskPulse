using Microsoft.EntityFrameworkCore;
using TaskPulse.Domain.Entities;

namespace TaskPulse.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Organization> Organizations { get; }
    DbSet<Project> Projects { get; }
    DbSet<BoardTask> BoardTasks { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<ApplicationUser> Users { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
