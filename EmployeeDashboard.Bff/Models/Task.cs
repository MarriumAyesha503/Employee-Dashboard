namespace EmployeeDashboard.Bff.Models;

public record TaskItem(
    int Id,
    string Title,
    DateTime DueDate,
    bool IsCompleted);

public record TaskStats(
    int TotalCount,
    int CompletedCount,
    double CompletionPercentage);

public record CreateTaskInput(
    int EmployeeId,
    string Title,
    DateTime DueDate);
