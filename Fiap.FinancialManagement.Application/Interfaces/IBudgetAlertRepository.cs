using Fiap.FinancialManagement.Domain.Entities;

namespace Fiap.FinancialManagement.Application.Interfaces;

public interface IBudgetAlertRepository : IRepository<BudgetAlert>
{
    Task<IReadOnlyCollection<BudgetAlert>> ListAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<BudgetAlert?> GetByIdAsync(Guid budgetAlertId, Guid userId, CancellationToken cancellationToken = default);
    Task<BudgetAlert?> GetByBudgetAsync(Guid budgetId, CancellationToken cancellationToken = default);
}
