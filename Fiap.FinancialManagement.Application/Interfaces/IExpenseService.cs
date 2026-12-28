using Fiap.FinancialManagement.Application.DTOs;

namespace Fiap.FinancialManagement.Application.Interfaces;

public interface IExpenseService
{
    Task<PagedResponse<ExpenseResponse>> ListAsync(ExpenseFilter filter, CancellationToken cancellationToken = default);
    Task<ExpenseResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ConvertedExpenseResponse> ConvertAsync(Guid id, string currency, CancellationToken cancellationToken = default);
    Task<ExpenseResponse> CreateAsync(SaveExpenseRequest request, CancellationToken cancellationToken = default);
    Task<ExpenseResponse> UpdateAsync(Guid id, SaveExpenseRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
