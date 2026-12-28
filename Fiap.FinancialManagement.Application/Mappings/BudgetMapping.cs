using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Domain.Entities;

namespace Fiap.FinancialManagement.Application.Mappings;

public static class BudgetMapping
{
    public static BudgetResponse ToResponse(this Budget budget)
    {
        return new BudgetResponse(
            BudgetId: budget.BudgetId,
            CategoryId: budget.CategoryId,
            Category: budget.Category.Name,
            Year: budget.Year,
            Month: budget.Month,
            Limit: budget.Limit.Value,
            Currency: budget.Limit.Currency,
            CreatedAt: budget.CreatedAt,
            UpdatedAt: budget.UpdatedAt);
    }

    public static BudgetAlertResponse ToResponse(this BudgetAlert alert)
    {
        return new BudgetAlertResponse(
            BudgetAlertId: alert.BudgetAlertId,
            BudgetId: alert.BudgetId,
            Category: alert.Budget.Category.Name,
            Year: alert.Budget.Year,
            Month: alert.Budget.Month,
            Limit: alert.Limit.Value,
            Spent: alert.Spent.Value,
            CreatedAt: alert.CreatedAt,
            UpdatedAt: alert.UpdatedAt);
    }
}
