using Fiap.FinancialManagement.Application.DTOs;

namespace Fiap.FinancialManagement.Application.Interfaces;

public interface IReportService
{
    Task<MonthlyBalanceResponse> GetMonthlyBalanceAsync(ReportPeriodRequest period, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<CategoryTotalResponse>> GetCategoryTotalsAsync(ReportPeriodRequest period, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<BudgetComparisonResponse>> GetBudgetComparisonAsync(ReportPeriodRequest period, CancellationToken cancellationToken = default);
}
