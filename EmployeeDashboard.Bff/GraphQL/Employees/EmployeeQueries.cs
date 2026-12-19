using EmployeeDashboard.Bff.Models;
using EmployeeDashboard.Bff.Services;

namespace EmployeeDashboard.Bff.GraphQL.Employees;

[ExtendObjectType("Query")]
public class EmployeeQueries
{
    public Task<List<Employee>> GetEmployeesAsync([Service] IEmployeeApiClient client, CancellationToken ct)
        => client.GetAllAsync(ct);

    public Task<Employee?> GetEmployeeByIdAsync(int id, [Service] IEmployeeApiClient client, CancellationToken ct)
        => client.GetByIdAsync(id, ct);
}
