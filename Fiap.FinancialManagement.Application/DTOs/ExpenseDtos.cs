using Fiap.FinancialManagement.Domain.Enums;

namespace Fiap.FinancialManagement.Application.DTOs;

public record SaveExpenseRequest(
    string Description,
    decimal Amount,
    DateTime Date,
    PaymentMethod PaymentMethod,
    Guid CategoryId);

public record ExpenseFilter(
    int Page = 1,
    int PageSize = 20,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    Guid? CategoryId = null,
    PaymentMethod? PaymentMethod = null) : IPeriodFilter;

public record ExpenseResponse(
    Guid ExpenseId,
    string Description,
    decimal Amount,
    string Currency,
    PaymentMethod PaymentMethod,
    DateTime Date,
    Guid CategoryId,
    string Category,
    DateTime CreatedAt,
    DateTime? UpdatedAt);

public record ConvertedExpenseResponse(
    Guid ExpenseId,
    decimal OriginalAmount,
    string OriginalCurrency,
    decimal ConvertedAmount,
    string ConvertedCurrency,
    decimal ExchangeRate);
