using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Domain.Entities;

namespace Fiap.FinancialManagement.Application.Interfaces;

public interface IIncomeRepository : IRepository<Income>
{
    Task<PagedResult<Income>> ListAsync(Guid userId, IncomeFilter filter, CancellationToken cancellationToken = default);
    Task<Income?> GetByIdAsync(Guid incomeId, Guid userId, CancellationToken cancellationToken = default);
}
