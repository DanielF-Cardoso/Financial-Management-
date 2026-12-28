using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fiap.FinancialManagement.Infrastructure.Persistence.Repositories;

public class BudgetAlertRepository : Repository<BudgetAlert>, IBudgetAlertRepository
{
    public BudgetAlertRepository(FinancialDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyCollection<BudgetAlert>> ListAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await Context.BudgetAlerts
            .AsNoTracking()
            .Include(alert => alert.Budget)
            .ThenInclude(budget => budget.Category)
            .Where(alert => alert.UserId == userId)
            .OrderByDescending(alert => alert.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task<BudgetAlert?> GetByIdAsync(Guid budgetAlertId, Guid userId, CancellationToken cancellationToken = default)
    {
        return Context.BudgetAlerts.FirstOrDefaultAsync(
            alert => alert.BudgetAlertId == budgetAlertId && alert.UserId == userId, cancellationToken);
    }

    public Task<BudgetAlert?> GetByBudgetAsync(Guid budgetId, CancellationToken cancellationToken = default)
    {
        return Context.BudgetAlerts.FirstOrDefaultAsync(alert => alert.BudgetId == budgetId, cancellationToken);
    }
}
