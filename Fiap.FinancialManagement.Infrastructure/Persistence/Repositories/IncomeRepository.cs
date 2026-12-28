using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fiap.FinancialManagement.Infrastructure.Persistence.Repositories;

public class IncomeRepository : Repository<Income>, IIncomeRepository
{
    public IncomeRepository(FinancialDbContext context) : base(context)
    {
    }

    public async Task<PagedResult<Income>> ListAsync(Guid userId, IncomeFilter filter, CancellationToken cancellationToken = default)
    {
        var query = Context.Incomes.AsNoTracking().Where(income => income.UserId == userId);

        if (filter.StartDate.HasValue)
        {
            var start = filter.StartDate.Value.Date;
            query = query.Where(income => income.Date >= start);
        }

        if (filter.EndDate.HasValue)
        {
            var end = filter.EndDate.Value.Date.AddDays(1);
            query = query.Where(income => income.Date < end);
        }

        var totalItems = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(income => income.Date)
            .ThenBy(income => income.IncomeId)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Income>(items, totalItems);
    }

    public Task<Income?> GetByIdAsync(Guid incomeId, Guid userId, CancellationToken cancellationToken = default)
    {
        return Context.Incomes.FirstOrDefaultAsync(
            income => income.IncomeId == incomeId && income.UserId == userId, cancellationToken);
    }
}
