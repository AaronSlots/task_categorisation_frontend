using System.Net.Http.Json;

namespace TaskCategorisation.Shared.Api;

/// <summary>Typed client for the Task Categorisation API. The user is identified by the bearer token, never by a parameter.</summary>
public sealed class TaskApiClient(HttpClient http)
{
    public async Task<IReadOnlyList<Role>> GetRolesAsync(CancellationToken ct = default) =>
        await http.GetFromJsonAsync<List<Role>>("api/roles", ct) ?? [];

    public Task<Role?> GetRoleAsync(Guid id, CancellationToken ct = default) => http.GetFromJsonAsync<Role>($"api/roles/{id}", ct);

    public Task<Role?> CreateRoleAsync(RoleRequest request, CancellationToken ct = default) => SendAsync<Role>(HttpMethod.Post, "api/roles", request, ct);

    public Task<Role?> UpdateRoleAsync(Guid id, RoleRequest request, CancellationToken ct = default) => SendAsync<Role>(HttpMethod.Put, $"api/roles/{id}", request, ct);

    public Task DeleteRoleAsync(Guid id, CancellationToken ct = default) => DeleteAsync($"api/roles/{id}", ct);

    public async Task<IReadOnlyList<Goal>> GetGoalsAsync(Guid? roleId = null, string? status = null, CancellationToken ct = default) =>
        await http.GetFromJsonAsync<List<Goal>>(WithQuery("api/goals", ("roleId", roleId?.ToString()), ("status", status)), ct) ?? [];

    public Task<Goal?> GetGoalAsync(Guid id, CancellationToken ct = default) => http.GetFromJsonAsync<Goal>($"api/goals/{id}", ct);

    public Task<Goal?> CreateGoalAsync(GoalRequest request, CancellationToken ct = default) => SendAsync<Goal>(HttpMethod.Post, "api/goals", request, ct);

    public Task<Goal?> UpdateGoalAsync(Guid id, GoalRequest request, CancellationToken ct = default) => SendAsync<Goal>(HttpMethod.Put, $"api/goals/{id}", request, ct);

    public Task DeleteGoalAsync(Guid id, CancellationToken ct = default) => DeleteAsync($"api/goals/{id}", ct);

    public async Task<IReadOnlyList<TaskItem>> GetTasksAsync(
        Guid? goalId = null, string? status = null, bool? isUrgent = null, bool? isImportant = null, bool syncCalendar = false, CancellationToken ct = default) =>
        await http.GetFromJsonAsync<List<TaskItem>>(
            WithQuery("api/tasks", ("goalId", goalId?.ToString()), ("status", status),
                ("isUrgent", isUrgent?.ToString().ToLowerInvariant()), ("isImportant", isImportant?.ToString().ToLowerInvariant()),
                ("syncCalendar", syncCalendar ? "true" : null)), ct) ?? [];

    /// <summary>With syncCalendar the linked Outlook event is read first, so a time moved in Outlook shows up as ScheduledAt.</summary>
    public Task<TaskItem?> GetTaskAsync(Guid id, bool syncCalendar = false, CancellationToken ct = default) =>
        http.GetFromJsonAsync<TaskItem>(WithQuery($"api/tasks/{id}", ("syncCalendar", syncCalendar ? "true" : null)), ct);

    /// <summary>The caller's plan limits and usage. Creating beyond a limit returns 403.</summary>
    public Task<PlanInfo?> GetPlanAsync(CancellationToken ct = default) => http.GetFromJsonAsync<PlanInfo>("api/me/plan", ct);

    public async Task<IReadOnlyList<CalendarEvent>> GetCalendarEventsAsync(DateTimeOffset from, DateTimeOffset to, CancellationToken ct = default) =>
        await http.GetFromJsonAsync<List<CalendarEvent>>(
            WithQuery("api/calendar/events", ("from", from.ToString("o")), ("to", to.ToString("o"))), ct) ?? [];

    public Task<TaskItem?> CreateTaskAsync(TaskRequest request, CancellationToken ct = default) => SendAsync<TaskItem>(HttpMethod.Post, "api/tasks", request, ct);

    public Task<TaskItem?> UpdateTaskAsync(Guid id, TaskRequest request, CancellationToken ct = default) => SendAsync<TaskItem>(HttpMethod.Put, $"api/tasks/{id}", request, ct);

    public Task DeleteTaskAsync(Guid id, CancellationToken ct = default) => DeleteAsync($"api/tasks/{id}", ct);

    private async Task<T?> SendAsync<T>(HttpMethod method, string url, object body, CancellationToken ct)
    {
        using var request = new HttpRequestMessage(method, url) { Content = JsonContent.Create(body) };
        using var response = await http.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(ct);
    }

    private async Task DeleteAsync(string url, CancellationToken ct)
    {
        using var response = await http.DeleteAsync(url, ct);
        response.EnsureSuccessStatusCode();
    }

    private static string WithQuery(string path, params (string Name, string? Value)[] parameters)
    {
        var query = string.Join('&', parameters.Where(p => p.Value is not null).Select(p => $"{p.Name}={Uri.EscapeDataString(p.Value!)}"));
        return query.Length == 0 ? path : $"{path}?{query}";
    }
}
