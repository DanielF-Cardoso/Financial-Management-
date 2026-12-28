using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Application.Interfaces;

namespace Fiap.FinancialManagement.Api.Endpoints;

public static class ReportEndpoints
{
    public static void MapReportEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/report").WithTags("Report").RequireAuthorization();

        group.MapGet("/balance", async (
            [AsParameters] ReportPeriodRequest period,
            IReportService reportService,
            CancellationToken cancellationToken) =>
        {
            var response = await reportService.GetMonthlyBalanceAsync(period, cancellationToken);
            return Results.Ok(response);
        })
        .WithSummary("Get the monthly balance")
        .Produces<MonthlyBalanceResponse>()
        .ProducesValidationProblem()
        .Produces(StatusCodes.Status401Unauthorized);

        group.MapGet("/categories", async (
            [AsParameters] ReportPeriodRequest period,
            IReportService reportService,
            CancellationToken cancellationToken) =>
        {
            var response = await reportService.GetCategoryTotalsAsync(period, cancellationToken);
            return Results.Ok(response);
        })
        .WithSummary("Get expense totals by category")
        .Produces<IReadOnlyCollection<CategoryTotalResponse>>()
        .ProducesValidationProblem()
        .Produces(StatusCodes.Status401Unauthorized);

        group.MapGet("/budgets", async (
            [AsParameters] ReportPeriodRequest period,
            IReportService reportService,
            CancellationToken cancellationToken) =>
        {
            var response = await reportService.GetBudgetComparisonAsync(period, cancellationToken);
            return Results.Ok(response);
        })
        .WithSummary("Compare budgets with actual expenses")
        .Produces<IReadOnlyCollection<BudgetComparisonResponse>>()
        .ProducesValidationProblem()
        .Produces(StatusCodes.Status401Unauthorized);
    }
}
