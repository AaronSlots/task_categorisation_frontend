namespace TaskCategorisation.Shared.Api;

public sealed record Role(Guid Id, string Name, int Priority);

public sealed record RoleRequest(string Name, int Priority);

public sealed record Goal(Guid Id, Guid RoleId, string Title, string Status, DateTimeOffset? TargetDate);

public sealed record GoalRequest(Guid RoleId, string Title, string Status = "active", DateTimeOffset? TargetDate = null);

public sealed record TaskItem(
    Guid Id, Guid? GoalId, string Title, bool IsUrgent, bool IsImportant, string Status,
    DateTimeOffset? ScheduledAt, DateTimeOffset? DueAt);

public sealed record TaskRequest(
    string Title, bool IsUrgent, bool IsImportant, Guid? GoalId = null, string Status = "todo",
    DateTimeOffset? ScheduledAt = null, DateTimeOffset? DueAt = null);
