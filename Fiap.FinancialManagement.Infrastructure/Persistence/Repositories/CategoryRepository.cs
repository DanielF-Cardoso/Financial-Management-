using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fiap.FinancialManagement.Infrastructure.Persistence.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(FinancialDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyCollection<Category>> ListSharedAsync(CancellationToken cancellationToken = default)
    {
        return await Context.Categories
            .AsNoTracking()
            .Where(category => category.UserId == null)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Category>> ListByUserAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await Context.Categories
            .AsNoTracking()
            .Where(category => category.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public Task<Category?> GetVisibleAsync(Guid categoryId, Guid userId, CancellationToken cancellationToken = default)
    {
        return Context.Categories.FirstOrDefaultAsync(
            category => category.CategoryId == categoryId && (category.UserId == null || category.UserId == userId),
            cancellationToken);
    }

    public Task<bool> NameExistsAsync(string name, Guid? userId, CancellationToken cancellationToken = default)
    {
        return Context.Categories.AnyAsync(
            category => category.Name == name && (category.UserId == null || category.UserId == userId),
            cancellationToken);
    }

    public async Task<bool> IsInUseAsync(Guid categoryId, CancellationToken cancellationToken = default)
    {
        return await Context.Expenses.AnyAsync(expense => expense.CategoryId == categoryId, cancellationToken)
            || await Context.Budgets.AnyAsync(budget => budget.CategoryId == categoryId, cancellationToken);
    }
}
