using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace Fiap.FinancialManagement.Infrastructure.Security;

public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<User> _passwordHasher = new();

    public string Hash(User user, string password)
    {
        return _passwordHasher.HashPassword(user, password);
    }

    public bool Verify(User user, string password)
    {
        var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        return result != PasswordVerificationResult.Failed;
    }
}
