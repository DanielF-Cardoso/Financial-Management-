using Fiap.FinancialManagement.Application.DTOs;

namespace Fiap.FinancialManagement.Application.Interfaces;

public interface IUserService
{
    Task<IReadOnlyCollection<UserResponse>> ListAsync(CancellationToken cancellationToken = default);
}
