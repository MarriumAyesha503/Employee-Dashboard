using GreenDonut;
using EmployeeDashboard.Bff.Models;
using EmployeeDashboard.Bff.Services;

namespace EmployeeDashboard.Bff.DataLoaders;

public class EmployeeMetricsByEmployeeIdDataLoader : BatchDataLoader<int, EmployeeMetrics>
{
    private readonly IEmployeeMetricsApiClient _employeeMetricsClient;

    public EmployeeMetricsByEmployeeIdDataLoader(
        IEmployeeMetricsApiClient employeeMetricsClient,
        IBatchScheduler batchScheduler,
        DataLoaderOptions options)
        : base(batchScheduler, options)
    {
        _employeeMetricsClient = employeeMetricsClient;
    }

    protected override Task<IReadOnlyDictionary<int, EmployeeMetrics>> LoadBatchAsync(
        IReadOnlyList<int> employeeIds,
        CancellationToken ct)
    {
        return _employeeMetricsClient.GetEmployeeMetricsBatchAsync(employeeIds, ct);
    }
}
