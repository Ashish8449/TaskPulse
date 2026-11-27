namespace TaskPulse.Domain.Enums;

public enum BoardTaskStatus
{
    Todo = 0,
    InProgress = 1,
    InReview = 2,
    Done = 3
}

public enum TaskPriority
{
    Low = 0,
    Medium = 1,
    High = 2,
    Urgent = 3
}

public static class Roles
{
    public const string Admin = "Admin";
    public const string Member = "Member";
}
