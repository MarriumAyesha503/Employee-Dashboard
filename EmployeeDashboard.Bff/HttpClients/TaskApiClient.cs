using System.Net.Http.Json;
using EmployeeDashboard.Bff.Models;

namespace EmployeeDashboard.Bff.Services;

public interface ITaskApiClient
{
    Task<List<TaskItem>> GetByEmployeeIdAsync(int employeeId, CancellationToken ct = default);
    Task<IReadOnlyDictionary<int, List<TaskItem>>> GetBatchAsync(IReadOnlyList<int> employeeIds, CancellationToken ct = default);
    Task<TaskItem> CreateAsync(CreateTaskInput input, CancellationToken ct = default);
    Task<TaskItem?> ToggleAsync(int taskId, CancellationToken ct = default);
}

public class TaskApiClient(HttpClient http) : ITaskApiClient
{
    public async Task<List<TaskItem>> GetByEmployeeIdAsync(int employeeId, CancellationToken ct = default)
        => await http.GetFromJsonAsync<List<TaskItem>>($"api/employees/{employeeId}/tasks", ct) ?? [];

    public async Task<IReadOnlyDictionary<int, List<TaskItem>>> GetBatchAsync(IReadOnlyList<int> employeeIds, CancellationToken ct = default)
    {
        var query = string.Join("&", employeeIds.Select(id => $"employeeIds={id}"));
        var list = await http.GetFromJsonAsync<List<TaskItem>>($"api/tasks/batch?{query}", ct) ?? [];

        var lookup = list.ToLookup(
            t => t.Id,
            t => new TaskItem(t.Id, t.Title, t.DueDate, t.IsCompleted));

        return employeeIds.ToDictionary(id => id, id => lookup[id].ToList());
    }
    public async Task<TaskItem> CreateAsync(CreateTaskInput input, CancellationToken ct = default)
    {
        var res = await http.PostAsJsonAsync("api/tasks", input, ct);
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<TaskItem>(ct))!;
    }

    public async Task<TaskItem?> ToggleAsync(int taskId, CancellationToken ct = default)
    {
        var res = await http.PatchAsync($"api/tasks/{taskId}/toggle", null, ct);
        if (!res.IsSuccessStatusCode) return null;
        return await res.Content.ReadFromJsonAsync<TaskItem>(ct);
    }
}
