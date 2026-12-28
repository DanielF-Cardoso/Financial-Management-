using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Domain.Entities;

namespace Fiap.FinancialManagement.Application.Mappings;

public static class UserMapping
{
    public static UserResponse ToResponse(this User user)
    {
        return new UserResponse(user.UserId, user.Name, user.Email, user.Role.ToString(), user.CreatedAt);
    }
}
