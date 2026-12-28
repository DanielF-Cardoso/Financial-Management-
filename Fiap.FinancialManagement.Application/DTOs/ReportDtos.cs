namespace Fiap.FinancialManagement.Application.DTOs;

public record ReportPeriodRequest(int Year, int Month);

public record MonthlyBalanceResponse(
    int Year,
    int Month,
    decimal TotalIncome,
    decimal TotalExpense,
    decimal Balance);

public record CategoryTotalResponse(Guid CategoryId, string Category, decimal Total);

public record BudgetComparisonResponse(
    Guid BudgetId,
    string Category,
    decimal Limit,
    decimal Spent,
    decimal Remaining);
