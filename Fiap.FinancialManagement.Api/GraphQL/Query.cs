using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Application.Interfaces;
using HotChocolate.Authorization;

namespace Fiap.FinancialManagement.Api.GraphQL;

[Authorize]
public class Query
{
    public Task<PagedResponse<ExpenseResponse>> GetExpensesAsync(
        [Service] IExpenseService expenseService,
        CancellationToken cancellationToken,
        int page = 1,
        int pageSize = 20)
    {
        return expenseService.ListAsync(new ExpenseFilter(page, pageSize), cancellationToken);
    }

    public Task<IReadOnlyCollection<CategoryResponse>> GetCategoriesAsync(
        [Service] ICategoryService categoryService,
        CancellationToken cancellationToken)
    {
        return categoryService.ListAsync(cancellationToken);
    }

    public Task<IReadOnlyCollection<BudgetResponse>> GetBudgetsAsync(
        [Service] IBudgetService budgetService,
        CancellationToken cancellationToken)
    {
        return budgetService.ListAsync(cancellationToken);
    }

    public Task<MonthlyBalanceResponse> GetMonthlyBalanceAsync(
        int year,
        int month,
        [Service] IReportService reportService,
        CancellationToken cancellationToken)
    {
        return reportService.GetMonthlyBalanceAsync(new ReportPeriodRequest(year, month), cancellationToken);
    }
}
