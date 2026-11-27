namespace TaskPulse.Application.Projects.Dtos;

public record ProjectDto(
    Guid Id,
    string Name,
    string Description,
    int TaskCount,
    DateTime CreatedAtUtc);
