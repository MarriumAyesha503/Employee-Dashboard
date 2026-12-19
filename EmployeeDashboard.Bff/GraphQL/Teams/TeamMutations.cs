using EmployeeDashboard.Bff.Models;
using EmployeeDashboard.Bff.Services;

namespace EmployeeDashboard.Bff.GraphQL.Teams;

[ExtendObjectType("Mutation")]
public class TeamMutations
{
    public Task<Team> CreateTeamAsync(CreateTeamInput input, [Service] ITeamApiClient client, CancellationToken ct)
        => client.CreateAsync(input, ct);
}