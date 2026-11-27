using TaskPulse.Domain.Common;

namespace TaskPulse.Domain.Entities;

public class Project : BaseEntity, IHasOrganization
{
    public Guid OrganizationId { get; set; }
    public Organization? Organization { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    public ICollection<BoardTask> Tasks { get; set; } = new List<BoardTask>();
}
