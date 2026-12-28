using Fiap.FinancialManagement.Domain.Entities;

namespace Fiap.FinancialManagement.Application.Interfaces;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<User>> ListAsync(CancellationToken cancellationToken = default);
}
