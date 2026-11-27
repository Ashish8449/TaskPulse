using FluentAssertions;
using TaskPulse.Application.Projects.Queries.GetProjects;
using TaskPulse.Application.Tests.Common;
using TaskPulse.Domain.Entities;
using Xunit;

namespace TaskPulse.Application.Tests.Projects;

public class GetProjectsQueryHandlerTests
{
    [Fact]
    public async Task Handle_ShouldOnlyReturnProjects_ForCurrentOrganization()
    {
        var myOrgId = Guid.NewGuid();
        var otherOrgId = Guid.NewGuid();

        var currentUser = new FakeCurrentUserService { OrganizationId = myOrgId };
        await using var context = TestDbContextFactory.Create(currentUser);

        context.Projects.AddRange(
            new Project { OrganizationId = myOrgId, Name = "Mine", Description = string.Empty },
            new Project { OrganizationId = otherOrgId, Name = "NotMine", Description = string.Empty });
        await context.SaveChangesAsync();

        var handler = new GetProjectsQueryHandler(context, currentUser);

        var result = await handler.Handle(new GetProjectsQuery(), default);

        result.Should().HaveCount(1);
        result[0].Name.Should().Be("Mine");
    }
}
