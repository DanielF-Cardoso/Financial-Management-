using Fiap.FinancialManagement.Application.DTOs;

namespace Fiap.FinancialManagement.Application.Interfaces;

public interface IIncomeService
{
    Task<PagedResponse<IncomeResponse>> ListAsync(IncomeFilter filter, CancellationToken cancellationToken = default);
    Task<IncomeResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IncomeResponse> CreateAsync(SaveIncomeRequest request, CancellationToken cancellationToken = default);
    Task<IncomeResponse> UpdateAsync(Guid id, SaveIncomeRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
