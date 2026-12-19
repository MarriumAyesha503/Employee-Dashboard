using EmployeeDashboard.Bff.DataLoaders;
using EmployeeDashboard.Bff.Models;
using EmployeeDashboard.Bff.Services;

namespace EmployeeDashboard.Bff.GraphQL.Employees;

[ExtendObjectType<Employee>]
public class EmployeeResolvers
{
    public Task<Team?> GetTeamAsync([Parent] Employee employee, TeamByTeamIdDataLoader loader, CancellationToken ct)
        => loader.LoadAsync(employee.TeamId, ct);

    public Task<EmployeeMetrics?> GetEmployeeMetricsAsync([Parent] Employee employee, EmployeeMetricsByEmployeeIdDataLoader loader, CancellationToken ct)
        => loader.LoadAsync(employee.Id, ct);

    public async Task<List<TaskItem>> GetTasksAsync([Parent] Employee employee, TasksByEmployeeIdDataLoader loader, CancellationToken ct)
        => await loader.LoadAsync(employee.Id, ct) ?? [];

    public async Task<TaskStats> GetTaskStatsAsync([Parent] Employee employee, TasksByEmployeeIdDataLoader loader, CancellationToken ct)
        {
            var tasks = await loader.LoadAsync(employee.Id, ct) ?? [];
            var completed = tasks.Count(t => t.IsCompleted);
            var pct = tasks.Count == 0 ? 0 : Math.Round((double)completed / tasks.Count * 100, 1);

            return new TaskStats(tasks.Count, completed, pct);
        }
}
