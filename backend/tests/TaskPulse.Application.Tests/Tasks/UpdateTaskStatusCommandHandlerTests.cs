using FluentAssertions;
using Moq;
using TaskPulse.Application.Common.Interfaces;
using TaskPulse.Application.Tasks.Commands.UpdateTaskStatus;
using TaskPulse.Application.Tasks.Dtos;
using TaskPulse.Application.Tests.Common;
using TaskPulse.Domain.Entities;
using TaskPulse.Domain.Enums;
using Xunit;

namespace TaskPulse.Application.Tests.Tasks;

public class UpdateTaskStatusCommandHandlerTests
{
    [Fact]
    public async Task Handle_ShouldMoveTaskToDone_AndBroadcastUpdate()
    {
        var currentUser = new FakeCurrentUserService();
        await using var context = TestDbContextFactory.Create(currentUser);

        var project = new Project { OrganizationId = currentUser.OrganizationId!.Value, Name = "Launch" };
        var task = new BoardTask
        {
            OrganizationId = currentUser.OrganizationId.Value,
            ProjectId = project.Id,
            Title = "Ship it",
            Status = BoardTaskStatus.InProgress,
        };
        context.Projects.Add(project);
        context.BoardTasks.Add(task);
        await context.SaveChangesAsync();

        var notifier = new Mock<IRealtimeNotifier>();
        var handler = new UpdateTaskStatusCommandHandler(context, currentUser, notifier.Object);

        var result = await handler.Handle(new UpdateTaskStatusCommand(task.Id, BoardTaskStatus.Done), default);

        result.Status.Should().Be(BoardTaskStatus.Done);

        var stored = await context.BoardTasks.FindAsync(task.Id);
        stored!.Status.Should().Be(BoardTaskStatus.Done);
        stored.UpdatedAtUtc.Should().NotBeNull();

        notifier.Verify(
            n => n.TaskUpdatedAsync(project.Id, It.Is<BoardTaskDto>(dto => dto.Status == BoardTaskStatus.Done)),
            Times.Once);
    }
}
