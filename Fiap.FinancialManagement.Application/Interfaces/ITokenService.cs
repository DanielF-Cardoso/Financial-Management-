using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Domain.Entities;

namespace Fiap.FinancialManagement.Application.Interfaces;

public interface ITokenService
{
    TokenResponse CreateToken(User user);
}
