using Fiap.FinancialManagement.Application.DTOs;

namespace Fiap.FinancialManagement.Application.Interfaces;

public interface IBudgetAlertService
{
    Task<IReadOnlyCollection<BudgetAlertResponse>> ListAsync(CancellationToken cancellationToken = default);
    Task<BudgetAlertResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task EvaluateAsync(Guid userId, Guid categoryId, int year, int month, CancellationToken cancellationToken = default);
}
