namespace EmployeeDashboard.Bff.Models;

public record Team(int Id, string Name);

public record TeamMetrics(
    int MemberCount,
    double AttendanceRate,
    int ApprovedLeaveDays);

public record CreateTeamInput(
    string Name,
    List<int>? MemberIds = null);
