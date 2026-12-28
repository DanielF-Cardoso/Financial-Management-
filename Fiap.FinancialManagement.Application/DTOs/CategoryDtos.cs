namespace Fiap.FinancialManagement.Application.DTOs;

public record SaveCategoryRequest(string Name);

public record CategoryResponse(Guid CategoryId, string Name, bool IsShared);
