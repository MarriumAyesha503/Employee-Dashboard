using System.Net.Http.Json;
using EmployeeDashboard.Bff.Models;

namespace EmployeeDashboard.Bff.Services;

public interface IEmployeeMetricsApiClient
{
    Task<IReadOnlyDictionary<int, EmployeeMetrics>> GetEmployeeMetricsBatchAsync(IReadOnlyList<int> employeeIds, CancellationToken ct = default);
    Task<TeamMetrics> GetTeamMetricsAsync(int teamId, CancellationToken ct = default);
}

public class EmployeeMetricsApiClient(HttpClient http) : IEmployeeMetricsApiClient
{
    public async Task<IReadOnlyDictionary<int, EmployeeMetrics>> GetEmployeeMetricsBatchAsync(IReadOnlyList<int> employeeIds, CancellationToken ct = default)
    {
        var query = string.Join("&", employeeIds.Select(id => $"employeeIds={id}"));
        var list = await http.GetFromJsonAsync<List<EmployeeMetricsResponse>>($"api/metrics/employees/batch?{query}", ct) ?? [];
        return list.ToDictionary(m => m.EmployeeId, m => new EmployeeMetrics(m.DaysPresent, m.DaysAbsent, m.ApprovedLeaveDays, m.PendingLeaveDays));
    }

    public async Task<TeamMetrics> GetTeamMetricsAsync(int teamId, CancellationToken ct = default)
        => (await http.GetFromJsonAsync<TeamMetrics>($"api/metrics/teams/{teamId}", ct))!;

    private record EmployeeMetricsResponse(int EmployeeId, int DaysPresent, int DaysAbsent, int ApprovedLeaveDays, int PendingLeaveDays);
}