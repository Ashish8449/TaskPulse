using FluentAssertions;
using Moq;
using TaskPulse.Application.Common.Exceptions;
using TaskPulse.Application.Common.Interfaces;
using TaskPulse.Application.Tasks.Commands.CreateTask;
using TaskPulse.Application.Tasks.Dtos;
using TaskPulse.Application.Tests.Common;
using TaskPulse.Domain.Entities;
using TaskPulse.Domain.Enums;
using Xunit;

namespace TaskPulse.Application.Tests.Tasks;

public class CreateTaskCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldCreateTask_AndNotifyRealtimeSubscribers()
    {
        var currentUser = new FakeCurrentUserService();
        await using var context = TestDbContextFactory.Create(currentUser);

        var project = new Project { OrganizationId = currentUser.OrganizationId!.Value, Name = "Launch" };
        context.Projects.Add(project);
        await context.SaveChangesAsync();

        var notifier = new Mock<IRealtimeNotifier>();
        var handler = new CreateTaskCommandHandler(context, currentUser, notifier.Object);

        var command = new CreateTaskCommand(project.Id, "Write spec", "Draft the spec", TaskPriority.High, null, null);

        var result = await handler.Handle(command, default);

        result.Title.Should().Be("Write spec");
        result.Status.Should().Be(BoardTaskStatus.Todo);

        notifier.Verify(
            n => n.TaskCreatedAsync(project.Id, It.Is<BoardTaskDto>(dto => dto.Id == result.Id)),
            Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowNotFound_WhenProjectBelongsToAnotherOrganization()
    {
        var currentUser = new FakeCurrentUserService();
        await using var context = TestDbContextFactory.Create(currentUser);

        var foreignProject = new Project { OrganizationId = Guid.NewGuid(), Name = "Someone else's" };
        context.Projects.Add(foreignProject);
        await context.SaveChangesAsync();

        var notifier = new Mock<IRealtimeNotifier>();
        var handler = new CreateTaskCommandHandler(context, currentUser, notifier.Object);

        var command = new CreateTaskCommand(foreignProject.Id, "Sneaky task", string.Empty, TaskPriority.Low, null, null);

        var act = () => handler.Handle(command, default);

        await act.Should().ThrowAsync<NotFoundException>();
        notifier.Verify(n => n.TaskCreatedAsync(It.IsAny<Guid>(), It.IsAny<BoardTaskDto>()), Times.Never);
    }
}
