using Fiap.FinancialManagement.Domain.Entities;

namespace Fiap.FinancialManagement.Application.Interfaces;

public interface ICategoryRepository : IRepository<Category>
{
    Task<IReadOnlyCollection<Category>> ListSharedAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Category>> ListByUserAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Category?> GetVisibleAsync(Guid categoryId, Guid userId, CancellationToken cancellationToken = default);
    Task<bool> NameExistsAsync(string name, Guid? userId, CancellationToken cancellationToken = default);
    Task<bool> IsInUseAsync(Guid categoryId, CancellationToken cancellationToken = default);
}
