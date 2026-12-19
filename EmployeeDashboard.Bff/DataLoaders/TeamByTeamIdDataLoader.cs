using GreenDonut;
using EmployeeDashboard.Bff.Models;
using EmployeeDashboard.Bff.Services;

namespace EmployeeDashboard.Bff.DataLoaders;

// Collects multiple TeamIds and fetches all Teams in 1 HTTP call
public class TeamByTeamIdDataLoader : BatchDataLoader<int, Team>
{
    private readonly ITeamApiClient _teamClient;

    public TeamByTeamIdDataLoader(
        ITeamApiClient teamClient,
        IBatchScheduler batchScheduler,
        DataLoaderOptions options)
        : base(batchScheduler, options)
    {
        _teamClient = teamClient;
    }

    protected override Task<IReadOnlyDictionary<int, Team>> LoadBatchAsync(
        IReadOnlyList<int> teamIds,
        CancellationToken ct)
    {
        return _teamClient.GetBatchAsync(teamIds, ct);
    }
}
