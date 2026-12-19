using GreenDonut;
using EmployeeDashboard.Bff.Models;
using EmployeeDashboard.Bff.Services;

namespace EmployeeDashboard.Bff.DataLoaders;

public class TasksByEmployeeIdDataLoader : BatchDataLoader<int, List<TaskItem>>
{
    private readonly ITaskApiClient _taskClient;

    public TasksByEmployeeIdDataLoader(
        ITaskApiClient taskClient,
        IBatchScheduler batchScheduler,
        DataLoaderOptions options)
        : base(batchScheduler, options)
    {
        _taskClient = taskClient;
    }

    protected override Task<IReadOnlyDictionary<int, List<TaskItem>>> LoadBatchAsync(
        IReadOnlyList<int> employeeIds,
        CancellationToken ct)
    {
        return _taskClient.GetBatchAsync(employeeIds, ct);
    }
}
