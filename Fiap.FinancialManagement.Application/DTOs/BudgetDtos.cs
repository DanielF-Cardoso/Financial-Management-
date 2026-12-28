namespace Fiap.FinancialManagement.Application.DTOs;

public record CreateBudgetRequest(Guid CategoryId, int Year, int Month, decimal Limit);

public record UpdateBudgetRequest(decimal Limit);

public record BudgetResponse(
    Guid BudgetId,
    Guid CategoryId,
    string Category,
    int Year,
    int Month,
    decimal Limit,
    string Currency,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record BudgetAlertResponse(
    Guid BudgetAlertId,
    Guid BudgetId,
    string Category,
    int Year,
    int Month,
    decimal Limit,
    decimal Spent,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
