using Fiap.FinancialManagement.Application.DTOs;

namespace Fiap.FinancialManagement.Application.Interfaces;

public interface IBudgetService
{
    Task<IReadOnlyCollection<BudgetResponse>> ListAsync(CancellationToken cancellationToken = default);
    Task<BudgetResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<BudgetResponse> CreateAsync(CreateBudgetRequest request, CancellationToken cancellationToken = default);
    Task<BudgetResponse> UpdateAsync(Guid id, UpdateBudgetRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
