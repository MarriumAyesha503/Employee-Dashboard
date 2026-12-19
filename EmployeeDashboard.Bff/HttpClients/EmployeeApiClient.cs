using System.Net.Http.Json;
using EmployeeDashboard.Bff.Models;

namespace EmployeeDashboard.Bff.Services;

public interface IEmployeeApiClient
{
    Task<Employee?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<List<Employee>> GetAllAsync(CancellationToken ct = default);
    Task<List<Employee>> GetByTeamIdAsync(int teamId, CancellationToken ct = default);
    Task<Employee> CreateAsync(CreateEmployeeInput input, CancellationToken ct = default);
}

public class EmployeeApiClient(HttpClient http) : IEmployeeApiClient
{
    public Task<Employee?> GetByIdAsync(int id, CancellationToken ct = default)
        => http.GetFromJsonAsync<Employee>($"api/employees/{id}", ct);

    public async Task<List<Employee>> GetAllAsync(CancellationToken ct = default)
        => await http.GetFromJsonAsync<List<Employee>>("api/employees", ct) ?? [];

    public async Task<List<Employee>> GetByTeamIdAsync(int teamId, CancellationToken ct = default)
        => await http.GetFromJsonAsync<List<Employee>>($"api/employees?teamId={teamId}", ct) ?? [];

    public async Task<Employee> CreateAsync(CreateEmployeeInput input, CancellationToken ct = default)
    {
        var res = await http.PostAsJsonAsync("api/employees", input, ct);
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<Employee>(ct))!;
    }
}