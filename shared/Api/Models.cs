namespace TaskCategorisation.Shared.Api;

public sealed record Role(Guid Id, string Name, int Priority);

public sealed record RoleRequest(string Name, int Priority);

public sealed record Goal(Guid Id, Guid RoleId, string Title, string Status, DateTimeOffset? TargetDate);

public sealed record GoalRequest(Guid RoleId, string Title, string Status = "active", DateTimeOffset? TargetDate = null);

public sealed record TaskItem(
    Guid Id, Guid? GoalId, string Title, bool IsUrgent, bool IsImportant, string Status,
    DateTimeOffset? ScheduledAt, DateTimeOffset? DueAt, int? DurationMinutes = null,
    string? CalendarEventId = null, string? CalendarWebLink = null, string? CalendarSyncError = null);

public sealed record TaskRequest(
    string Title, bool IsUrgent, bool IsImportant, Guid? GoalId = null, string Status = "todo",
    DateTimeOffset? ScheduledAt = null, DateTimeOffset? DueAt = null, int? DurationMinutes = null, bool? AddToCalendar = null);

public sealed record PlanLimits(string Plan, int? MaxRoles, int? MaxGoals, int? MaxTasks);

public sealed record PlanUsage(int Roles, int Goals, int Tasks);

public sealed record PlanInfo(PlanLimits Limits, PlanUsage Usage);

public sealed record CalendarEvent(string Id, string? WebLink, DateTimeOffset Start, DateTimeOffset End, string? Subject);
