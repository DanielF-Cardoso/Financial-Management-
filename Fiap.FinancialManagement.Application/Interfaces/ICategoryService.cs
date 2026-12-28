using Fiap.FinancialManagement.Application.DTOs;

namespace Fiap.FinancialManagement.Application.Interfaces;

public interface ICategoryService
{
    Task<IReadOnlyCollection<CategoryResponse>> ListAsync(CancellationToken cancellationToken = default);
    Task<CategoryResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<CategoryResponse> CreateAsync(SaveCategoryRequest request, CancellationToken cancellationToken = default);
    Task<CategoryResponse> CreateSharedAsync(SaveCategoryRequest request, CancellationToken cancellationToken = default);
    Task<CategoryResponse> UpdateAsync(Guid id, SaveCategoryRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
