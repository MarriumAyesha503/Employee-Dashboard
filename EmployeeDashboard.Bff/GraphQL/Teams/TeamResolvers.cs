using EmployeeDashboard.Bff.Models;
using EmployeeDashboard.Bff.Services;

namespace EmployeeDashboard.Bff.GraphQL.Teams;

[ExtendObjectType<Team>]
public class TeamResolvers
{
    public Task<List<Employee>> GetTeamMembersAsync([Parent] Team team, [Service] IEmployeeApiClient client, CancellationToken ct)
        => client.GetByTeamIdAsync(team.Id, ct);

    public Task<TeamMetrics> GetTeamMetricsAsync([Parent] Team team, [Service] IEmployeeMetricsApiClient client, CancellationToken ct)
        => client.GetTeamMetricsAsync(team.Id, ct);
}