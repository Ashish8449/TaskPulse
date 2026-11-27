using FluentAssertions;
using TaskPulse.Application.Projects.Commands.CreateProject;
using TaskPulse.Application.Tests.Common;
using Xunit;

namespace TaskPulse.Application.Tests.Projects;

public class CreateProjectCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldCreateProject_ScopedToCurrentOrganization()
    {
        var currentUser = new FakeCurrentUserService();
        await using var context = TestDbContextFactory.Create(currentUser);

        var handler = new CreateProjectCommandHandler(context, currentUser);

        var result = await handler.Handle(new CreateProjectCommand("Apollo", "Launch readiness"), default);

        result.Name.Should().Be("Apollo");
        result.TaskCount.Should().Be(0);

        var stored = await context.Projects.FindAsync(result.Id);
        stored.Should().NotBeNull();
        stored!.OrganizationId.Should().Be(currentUser.OrganizationId!.Value);
    }
}
