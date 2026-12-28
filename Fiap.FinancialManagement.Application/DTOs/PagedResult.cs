namespace Fiap.FinancialManagement.Application.DTOs;

public record PagedResult<T>(IReadOnlyCollection<T> Items, int TotalItems);
