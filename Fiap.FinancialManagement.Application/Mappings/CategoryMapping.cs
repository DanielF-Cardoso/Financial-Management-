using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Domain.Entities;

namespace Fiap.FinancialManagement.Application.Mappings;

public static class CategoryMapping
{
    public static CategoryResponse ToResponse(this Category category)
    {
        return new CategoryResponse(category.CategoryId, category.Name, category.IsShared);
    }
}
