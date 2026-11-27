using Microsoft.EntityFrameworkCore;
using TaskPulse.Application.Common.Interfaces;
using TaskPulse.Application.Tasks.Dtos;
using TaskPulse.Domain.Entities;

namespace TaskPulse.Application.Common.Mappings;

public static class BoardTaskMappingExtensions
{
    public static async Task<BoardTaskDto> ToDtoAsync(this BoardTask task, IApplicationDbContext context, CancellationToken ct)
    {
        string? assigneeName = null;
        if (task.AssigneeId.HasValue)
        {
            assigneeName = await context.Users
                .Where(u => u.Id == task.AssigneeId.Value)
                .Select(u => u.FullName)
                .FirstOrDefaultAsync(ct);
        }

        return new BoardTaskDto(
            task.Id,
            task.ProjectId,
            task.Title,
            task.Description,
            task.Status,
            task.Priority,
            task.AssigneeId,
            assigneeName,
            task.DueDateUtc,
            task.CreatedAtUtc,
            task.UpdatedAtUtc);
    }
}
