using Fiap.FinancialManagement.Domain.Entities;

namespace Fiap.FinancialManagement.Application.Interfaces;

public interface IBudgetRepository : IRepository<Budget>
{
    Task<IReadOnlyCollection<Budget>> ListAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Budget?> GetByIdAsync(Guid budgetId, Guid userId, CancellationToken cancellationToken = default);
    Task<Budget?> GetByPeriodAsync(Guid userId, Guid categoryId, int year, int month, CancellationToken cancellationToken = default);
}
