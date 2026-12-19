using EmployeeDashboard.Bff.Models;
using EmployeeDashboard.Bff.Services;

namespace EmployeeDashboard.Bff.GraphQL.Teams;

[ExtendObjectType("Query")]
public class TeamQueries
{
    public Task<Team?> GetTeamByIdAsync(int id, [Service] ITeamApiClient client, CancellationToken ct)
        => client.GetByIdAsync(id, ct);

    public Task<List<Team>> GetTeamsAsync([Service] ITeamApiClient client, CancellationToken ct)
        => client.GetAllAsync(ct);
}