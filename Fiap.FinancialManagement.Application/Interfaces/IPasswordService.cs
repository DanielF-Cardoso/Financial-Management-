using Fiap.FinancialManagement.Domain.Entities;

namespace Fiap.FinancialManagement.Application.Interfaces;

public interface IPasswordService
{
    string Hash(User user, string password);
    bool Verify(User user, string password);
}
