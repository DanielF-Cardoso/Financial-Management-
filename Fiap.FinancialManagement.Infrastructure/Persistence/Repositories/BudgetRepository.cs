using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fiap.FinancialManagement.Infrastructure.Persistence.Repositories;

public class BudgetRepository : Repository<Budget>, IBudgetRepository
{
    public BudgetRepository(FinancialDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyCollection<Budget>> ListAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await Context.Budgets
            .AsNoTracking()
            .Include(budget => budget.Category)
            .Where(budget => budget.UserId == userId)
            .OrderByDescending(budget => budget.Year)
            .ThenByDescending(budget => budget.Month)
            .ToListAsync(cancellationToken);
    }

    public async Task<Budget?> GetByIdAsync(Guid budgetId, Guid userId, CancellationToken cancellationToken = default)
    {
        var budget = await Context.Budgets.FirstOrDefaultAsync(
            item => item.BudgetId == budgetId && item.UserId == userId, cancellationToken);

        if (budget is not null)
        {
            await Context.Entry(budget).Reference(item => item.Category).LoadAsync(cancellationToken);
        }

        return budget;
    }

    public Task<Budget?> GetByPeriodAsync(
        Guid userId,
        Guid categoryId,
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        return Context.Budgets.FirstOrDefaultAsync(
            budget => budget.UserId == userId
                && budget.CategoryId == categoryId
                && budget.Year == year
                && budget.Month == month,
            cancellationToken);
    }
}
