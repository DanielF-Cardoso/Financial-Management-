using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Application.Interfaces;
using FluentValidation;

namespace Fiap.FinancialManagement.Application.Services;

public class ReportService : IReportService
{
    private readonly IReportRepository _reportRepository;
    private readonly ICurrentUser _currentUser;
    private readonly ICacheService _cacheService;
    private readonly IValidator<ReportPeriodRequest> _validator;

    public ReportService(
        IReportRepository reportRepository,
        ICurrentUser currentUser,
        ICacheService cacheService,
        IValidator<ReportPeriodRequest> validator)
    {
        _reportRepository = reportRepository;
        _currentUser = currentUser;
        _cacheService = cacheService;
        _validator = validator;
    }

    public Task<MonthlyBalanceResponse> GetMonthlyBalanceAsync(ReportPeriodRequest period, CancellationToken cancellationToken = default)
    {
        return GetAsync("balance", period, _reportRepository.GetMonthlyBalanceAsync, cancellationToken);
    }

    public Task<IReadOnlyCollection<CategoryTotalResponse>> GetCategoryTotalsAsync(ReportPeriodRequest period, CancellationToken cancellationToken = default)
    {
        return GetAsync("categories", period, _reportRepository.GetCategoryTotalsAsync, cancellationToken);
    }

    public Task<IReadOnlyCollection<BudgetComparisonResponse>> GetBudgetComparisonAsync(ReportPeriodRequest period, CancellationToken cancellationToken = default)
    {
        return GetAsync("budgets", period, _reportRepository.GetBudgetComparisonAsync, cancellationToken);
    }

    private async Task<T> GetAsync<T>(
        string name,
        ReportPeriodRequest period,
        Func<Guid, ReportPeriodRequest, CancellationToken, Task<T>> query,
        CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(period, cancellationToken);

        var userId = _currentUser.UserId;

        return await _cacheService.GetOrCreateAsync(
            CacheScopes.Reports(userId),
            $"{name}:{period.Year}:{period.Month}",
            () => query(userId, period, cancellationToken));
    }
}
