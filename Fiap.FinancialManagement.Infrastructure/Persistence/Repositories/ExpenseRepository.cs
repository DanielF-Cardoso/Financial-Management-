using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Domain.Entities;
using Fiap.FinancialManagement.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace Fiap.FinancialManagement.Infrastructure.Persistence.Repositories;

public class ExpenseRepository : Repository<Expense>, IExpenseRepository
{
    public ExpenseRepository(FinancialDbContext context) : base(context)
    {
    }

    public async Task<PagedResult<Expense>> ListAsync(Guid userId, ExpenseFilter filter, CancellationToken cancellationToken = default)
    {
        var query = Context.Expenses.AsNoTracking().Where(expense => expense.UserId == userId);

        if (filter.StartDate.HasValue)
        {
            var start = filter.StartDate.Value.Date;
            query = query.Where(expense => expense.Date >= start);
        }

        if (filter.EndDate.HasValue)
        {
            var end = filter.EndDate.Value.Date.AddDays(1);
            query = query.Where(expense => expense.Date < end);
        }

        if (filter.CategoryId.HasValue)
        {
            query = query.Where(expense => expense.CategoryId == filter.CategoryId.Value);
        }

        if (filter.PaymentMethod.HasValue)
        {
            query = query.Where(expense => expense.PaymentMethod == filter.PaymentMethod.Value);
        }

        var totalItems = await query.CountAsync(cancellationToken);

        var items = await query
            .Include(expense => expense.Category)
            .OrderByDescending(expense => expense.Date)
            .ThenBy(expense => expense.ExpenseId)
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Expense>(items, totalItems);
    }

    public Task<Expense?> GetByIdAsync(Guid expenseId, Guid userId, CancellationToken cancellationToken = default)
    {
        return Context.Expenses
            .Include(expense => expense.Category)
            .FirstOrDefaultAsync(expense => expense.ExpenseId == expenseId && expense.UserId == userId, cancellationToken);
    }

    public async Task<Money> GetTotalAsync(
        Guid userId,
        Guid categoryId,
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        var start = new DateTime(year, month, 1);
        var end = start.AddMonths(1);

        var total = await Context.Expenses
            .Where(expense => expense.UserId == userId
                && expense.CategoryId == categoryId
                && expense.Date >= start
                && expense.Date < end)
            .SumAsync(expense => expense.Amount.Value, cancellationToken);

        return new Money(total);
    }
}
