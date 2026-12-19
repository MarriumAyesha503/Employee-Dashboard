using EmployeeDashboard.Bff.Models;
using EmployeeDashboard.Bff.Services;

namespace EmployeeDashboard.Bff.GraphQL.Employees;

[ExtendObjectType("Mutation")]
public class EmployeeMutations
{
    public Task<Employee> CreateEmployeeAsync(CreateEmployeeInput input, [Service] IEmployeeApiClient client, CancellationToken ct)
        => client.CreateAsync(input, ct);
}
