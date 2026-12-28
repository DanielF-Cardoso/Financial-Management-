namespace Fiap.FinancialManagement.Application.DTOs;

public interface IPeriodFilter
{
    int Page { get; }
    int PageSize { get; }
    DateTime? StartDate { get; }
    DateTime? EndDate { get; }
}
