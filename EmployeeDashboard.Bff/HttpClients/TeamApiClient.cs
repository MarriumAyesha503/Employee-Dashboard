using System.Net.Http.Json;
using EmployeeDashboard.Bff.Models;

namespace EmployeeDashboard.Bff.Services;

public interface ITeamApiClient
{
    Task<Team?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<List<Team>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyDictionary<int, Team>> GetBatchAsync(IReadOnlyList<int> ids, CancellationToken ct = default);
    Task<Team> CreateAsync(CreateTeamInput input, CancellationToken ct = default);
}

public class TeamApiClient(HttpClient http) : ITeamApiClient
{
    public Task<Team?> GetByIdAsync(int id, CancellationToken ct = default)
        => http.GetFromJsonAsync<Team>($"api/teams/{id}", ct);

    public async Task<List<Team>> GetAllAsync(CancellationToken ct = default)
        => await http.GetFromJsonAsync<List<Team>>("api/teams", ct) ?? [];

    public async Task<IReadOnlyDictionary<int, Team>> GetBatchAsync(IReadOnlyList<int> ids, CancellationToken ct = default)
    {
        var query = string.Join("&", ids.Select(id => $"ids={id}"));
        var teams = await http.GetFromJsonAsync<List<Team>>($"api/teams/batch?{query}", ct) ?? [];
        return teams.ToDictionary(t => t.Id);
    }

    public async Task<Team> CreateAsync(CreateTeamInput input, CancellationToken ct = default)
    {
        var res = await http.PostAsJsonAsync("api/teams", input, ct);
        res.EnsureSuccessStatusCode();
        return (await res.Content.ReadFromJsonAsync<Team>(ct))!;
    }
}