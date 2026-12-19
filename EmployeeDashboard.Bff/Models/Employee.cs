namespace EmployeeDashboard.Bff.Models;

public record Employee(
    int Id,
    string FullName,
    string Email,
    string Title,
    int TeamId);

public record EmployeeMetrics(
    int DaysPresent,
    int DaysAbsent,
    int ApprovedLeaveDays,
    int PendingLeaveDays);

public record CreateEmployeeInput(
    string FirstName,
    string LastName,
    string Email,
    string Title,
    int TeamId,       
    decimal Salary,
    string SsnLast4);

