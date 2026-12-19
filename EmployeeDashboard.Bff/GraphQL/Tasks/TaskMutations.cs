using EmployeeDashboard.Bff.Models;
using EmployeeDashboard.Bff.Services;

namespace EmployeeDashboard.Bff.GraphQL.Tasks;

[ExtendObjectType("Mutation")]
public class TaskMutations
{
    public Task<TaskItem> CreateTaskAsync(CreateTaskInput input, [Service] ITaskApiClient client, CancellationToken ct)
        => client.CreateAsync(input, ct);

    public Task<TaskItem?> ToggleTaskCompletionAsync(int taskId, [Service] ITaskApiClient client, CancellationToken ct)
        => client.ToggleAsync(taskId, ct);
}
