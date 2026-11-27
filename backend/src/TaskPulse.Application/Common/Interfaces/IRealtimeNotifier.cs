using TaskPulse.Application.Tasks.Dtos;

namespace TaskPulse.Application.Common.Interfaces;

public interface IRealtimeNotifier
{
    Task TaskCreatedAsync(Guid projectId, BoardTaskDto task);
    Task TaskUpdatedAsync(Guid projectId, BoardTaskDto task);
    Task TaskDeletedAsync(Guid projectId, Guid taskId);
}
