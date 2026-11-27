using Microsoft.AspNetCore.SignalR;
using TaskPulse.Api.Hubs;
using TaskPulse.Application.Common.Interfaces;
using TaskPulse.Application.Tasks.Dtos;

namespace TaskPulse.Api.Services;

public class RealtimeNotifier : IRealtimeNotifier
{
    private readonly IHubContext<BoardHub> _hubContext;

    public RealtimeNotifier(IHubContext<BoardHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public Task TaskCreatedAsync(Guid projectId, BoardTaskDto task) =>
        _hubContext.Clients.Group(BoardHub.ProjectGroup(projectId)).SendAsync("TaskCreated", task);

    public Task TaskUpdatedAsync(Guid projectId, BoardTaskDto task) =>
        _hubContext.Clients.Group(BoardHub.ProjectGroup(projectId)).SendAsync("TaskUpdated", task);

    public Task TaskDeletedAsync(Guid projectId, Guid taskId) =>
        _hubContext.Clients.Group(BoardHub.ProjectGroup(projectId)).SendAsync("TaskDeleted", new { projectId, taskId });
}
