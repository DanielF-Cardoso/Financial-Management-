namespace Fiap.FinancialManagement.Application.DTOs;

public record SaveIncomeRequest(string Description, decimal Amount, DateTime Date);

public record IncomeFilter(
    int Page = 1,
    int PageSize = 20,
    DateTime? StartDate = null,
    DateTime? EndDate = null) : IPeriodFilter;

public record IncomeResponse(
    Guid IncomeId,
    string Description,
    decimal Amount,
    string Currency,
    DateTime Date,
    DateTime CreatedAt,
    DateTime? UpdatedAt);
