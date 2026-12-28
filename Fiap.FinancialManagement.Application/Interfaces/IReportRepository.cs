using Fiap.FinancialManagement.Application.DTOs;

namespace Fiap.FinancialManagement.Application.Interfaces;

public interface IReportRepository
{
    Task<MonthlyBalanceResponse> GetMonthlyBalanceAsync(Guid userId, ReportPeriodRequest period, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<CategoryTotalResponse>> GetCategoryTotalsAsync(Guid userId, ReportPeriodRequest period, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<BudgetComparisonResponse>> GetBudgetComparisonAsync(Guid userId, ReportPeriodRequest period, CancellationToken cancellationToken = default);
}
