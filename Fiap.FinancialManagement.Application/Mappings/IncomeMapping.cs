using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Domain.Entities;

namespace Fiap.FinancialManagement.Application.Mappings;

public static class IncomeMapping
{
    public static IncomeResponse ToResponse(this Income income)
    {
        return new IncomeResponse(
            IncomeId: income.IncomeId,
            Description: income.Description,
            Amount: income.Amount.Value,
            Currency: income.Amount.Currency,
            Date: income.Date,
            CreatedAt: income.CreatedAt,
            UpdatedAt: income.UpdatedAt);
    }
}
