using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Domain.Entities;

namespace Fiap.FinancialManagement.Application.Mappings;

public static class ExpenseMapping
{
    public static ExpenseResponse ToResponse(this Expense expense)
    {
        return new ExpenseResponse(
            ExpenseId: expense.ExpenseId,
            Description: expense.Description,
            Amount: expense.Amount.Value,
            Currency: expense.Amount.Currency,
            PaymentMethod: expense.PaymentMethod,
            Date: expense.Date,
            CategoryId: expense.CategoryId,
            Category: expense.Category.Name,
            CreatedAt: expense.CreatedAt,
            UpdatedAt: expense.UpdatedAt);
    }
}
