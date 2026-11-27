using Microsoft.EntityFrameworkCore;
using TaskPulse.Application.Common.Interfaces;
using TaskPulse.Infrastructure.Persistence;

namespace TaskPulse.Application.Tests.Common;

public static class TestDbContextFactory
{
    public static ApplicationDbContext Create(ICurrentUserService? currentUserService = null)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options, currentUserService);
    }
}
