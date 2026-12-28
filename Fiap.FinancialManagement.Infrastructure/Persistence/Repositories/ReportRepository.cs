using Dapper;
using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Application.Interfaces;
using Microsoft.Data.SqlClient;

namespace Fiap.FinancialManagement.Infrastructure.Persistence.Repositories;

public class ReportRepository : IReportRepository
{
    private const string MonthlyBalanceSql = """
        SELECT
            (SELECT COALESCE(SUM(Amount), 0) FROM Incomes
             WHERE UserId = @UserId AND Date >= @Start AND Date < @End) AS TotalIncome,
            (SELECT COALESCE(SUM(Amount), 0) FROM Expenses
             WHERE UserId = @UserId AND Date >= @Start AND Date < @End) AS TotalExpense
        """;

    private const string CategoryTotalsSql = """
        SELECT c.CategoryId, c.Name AS Category, SUM(e.Amount) AS Total
        FROM Expenses e
        INNER JOIN Categories c ON c.CategoryId = e.CategoryId
        WHERE e.UserId = @UserId AND e.Date >= @Start AND e.Date < @End
        GROUP BY c.CategoryId, c.Name
        ORDER BY Total DESC
        """;

    private const string BudgetComparisonSql = """
        SELECT
            b.BudgetId,
            c.Name AS Category,
            b.Limit,
            COALESCE(SUM(e.Amount), 0) AS Spent,
            b.Limit - COALESCE(SUM(e.Amount), 0) AS Remaining
        FROM Budgets b
        INNER JOIN Categories c ON c.CategoryId = b.CategoryId
        LEFT JOIN Expenses e ON e.CategoryId = b.CategoryId
            AND e.UserId = b.UserId
            AND e.Date >= @Start
            AND e.Date < @End
        WHERE b.UserId = @UserId AND b.Year = @Year AND b.Month = @Month
        GROUP BY b.BudgetId, c.Name, b.Limit
        ORDER BY c.Name
        """;

    private readonly string _connectionString;

    public ReportRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<MonthlyBalanceResponse> GetMonthlyBalanceAsync(
        Guid userId,
        ReportPeriodRequest period,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new SqlConnection(_connectionString);

        var totals = await connection.QuerySingleAsync<MonthlyTotals>(
            CreateCommand(MonthlyBalanceSql, userId, period, cancellationToken));

        return new MonthlyBalanceResponse(
            period.Year,
            period.Month,
            totals.TotalIncome,
            totals.TotalExpense,
            totals.TotalIncome - totals.TotalExpense);
    }

    public Task<IReadOnlyCollection<CategoryTotalResponse>> GetCategoryTotalsAsync(
        Guid userId,
        ReportPeriodRequest period,
        CancellationToken cancellationToken = default)
    {
        return QueryAsync<CategoryTotalResponse>(CategoryTotalsSql, userId, period, cancellationToken);
    }

    public Task<IReadOnlyCollection<BudgetComparisonResponse>> GetBudgetComparisonAsync(
        Guid userId,
        ReportPeriodRequest period,
        CancellationToken cancellationToken = default)
    {
        return QueryAsync<BudgetComparisonResponse>(BudgetComparisonSql, userId, period, cancellationToken);
    }

    private async Task<IReadOnlyCollection<T>> QueryAsync<T>(
        string sql,
        Guid userId,
        ReportPeriodRequest period,
        CancellationToken cancellationToken)
    {
        await using var connection = new SqlConnection(_connectionString);
        var rows = await connection.QueryAsync<T>(CreateCommand(sql, userId, period, cancellationToken));
        return rows.AsList();
    }

    private static CommandDefinition CreateCommand(
        string sql,
        Guid userId,
        ReportPeriodRequest period,
        CancellationToken cancellationToken)
    {
        var start = new DateTime(period.Year, period.Month, 1);

        var parameters = new
        {
            UserId = userId,
            Start = start,
            End = start.AddMonths(1),
            period.Year,
            period.Month
        };

        return new CommandDefinition(sql, parameters, cancellationToken: cancellationToken);
    }

    private record MonthlyTotals(decimal TotalIncome, decimal TotalExpense);
}
