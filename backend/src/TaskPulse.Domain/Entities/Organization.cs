using TaskPulse.Domain.Common;

namespace TaskPulse.Domain.Entities;

public class Organization : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;

    public ICollection<Project> Projects { get; set; } = new List<Project>();
}
