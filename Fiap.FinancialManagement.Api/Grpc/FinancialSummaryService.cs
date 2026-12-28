using System.Globalization;
using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Application.Interfaces;
using Grpc.Core;
using Microsoft.AspNetCore.Authorization;

namespace Fiap.FinancialManagement.Api.Grpc;

[Authorize]
public class FinancialSummaryService : FinancialSummary.FinancialSummaryBase
{
    private readonly IReportService _reportService;

    public FinancialSummaryService(IReportService reportService)
    {
        _reportService = reportService;
    }

    public override async Task<MonthlySummaryReply> GetMonthlySummary(
        MonthlySummaryRequest request,
        ServerCallContext context)
    {
        var period = new ReportPeriodRequest(request.Year, request.Month);
        var balance = await _reportService.GetMonthlyBalanceAsync(period, context.CancellationToken);
        var categories = await _reportService.GetCategoryTotalsAsync(period, context.CancellationToken);

        var reply = new MonthlySummaryReply
        {
            Year = balance.Year,
            Month = balance.Month,
            TotalIncome = Format(balance.TotalIncome),
            TotalExpense = Format(balance.TotalExpense),
            Balance = Format(balance.Balance)
        };

        reply.Categories.AddRange(categories.Select(category => new CategorySummary
        {
            Category = category.Category,
            Total = Format(category.Total)
        }));

        return reply;
    }

    private static string Format(decimal value)
    {
        return value.ToString("F2", CultureInfo.InvariantCulture);
    }
}
