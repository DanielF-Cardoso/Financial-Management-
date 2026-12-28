using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Domain.Entities;
using Fiap.FinancialManagement.Domain.ValueObjects;

namespace Fiap.FinancialManagement.Application.Interfaces;

public interface IExpenseRepository : IRepository<Expense>
{
    Task<PagedResult<Expense>> ListAsync(Guid userId, ExpenseFilter filter, CancellationToken cancellationToken = default);
    Task<Expense?> GetByIdAsync(Guid expenseId, Guid userId, CancellationToken cancellationToken = default);
    Task<Money> GetTotalAsync(Guid userId, Guid categoryId, int year, int month, CancellationToken cancellationToken = default);
}
