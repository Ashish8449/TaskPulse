using TaskPulse.Domain.Common;
using TaskPulse.Domain.Enums;

namespace TaskPulse.Domain.Entities;

public class BoardTask : BaseEntity, IHasOrganization
{
    public Guid OrganizationId { get; set; }

    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public BoardTaskStatus Status { get; set; } = BoardTaskStatus.Todo;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public Guid? AssigneeId { get; set; }
    public ApplicationUser? Assignee { get; set; }

    public DateTime? DueDateUtc { get; set; }
}
