using System.Net;
using System.Net.Http.Json;
using Fiap.FinancialManagement.Api.Grpc;
using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Infrastructure.ExternalServices;
using Fiap.FinancialManagement.IntegrationTests.Support;
using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace Fiap.FinancialManagement.IntegrationTests;

public class ApiTests : IClassFixture<ApiFactory>
{
    private const string Period = "year=2026&month=12";

    private readonly ApiFactory _factory;
    private readonly HttpClient _client;

    public ApiTests(ApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData("/api/expense")]
    [InlineData("/api/budget")]
    [InlineData("/api/report/balance?year=2026&month=12")]
    public async Task ProtectedEndpoints_RequireToken(string url)
    {
        var response = await _client.GetAsync(url, Token);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task HealthCheck_ReportsDatabaseAsHealthy()
    {
        Assert.Equal("Healthy", await _client.GetStringAsync("/health", Token));
    }

    [Fact]
    public async Task CorrelationId_IsReturnedInResponse()
    {
        _client.DefaultRequestHeaders.Add("X-Correlation-Id", "test123");

        var response = await _client.GetAsync("/api/info", Token);

        Assert.Equal("test123", response.Headers.GetValues("X-Correlation-Id").Single());
    }

    [Fact]
    public async Task Expense_CanBeCreatedUpdatedAndDeleted()
    {
        await _client.AuthenticateAsync();
        var expense = await _client.CreateExpenseAsync(100);
        var url = $"/api/expense/{expense.ExpenseId}";

        var update = await _client.PutAsJsonAsync(
            url,
            new SaveExpenseRequest("Dinner", 60, expense.Date, expense.PaymentMethod, expense.CategoryId),
            Token);
        update.EnsureSuccessStatusCode();

        var updated = await _client.GetAsAsync<ExpenseResponse>(url);
        Assert.Equal("Dinner", updated.Description);
        Assert.Equal(60, updated.Amount);
        Assert.Equal("Food", updated.Category);

        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync(url, Token)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync(url, Token)).StatusCode);
    }

    [Fact]
    public async Task Expense_IsNotVisibleToAnotherUser()
    {
        await _client.AuthenticateAsync();
        var expense = await _client.CreateExpenseAsync(100);

        var otherClient = _factory.CreateClient();
        await otherClient.AuthenticateAsync();
        var url = $"/api/expense/{expense.ExpenseId}";

        Assert.Equal(HttpStatusCode.NotFound, (await otherClient.GetAsync(url, Token)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await otherClient.DeleteAsync(url, Token)).StatusCode);
        Assert.Empty((await otherClient.GetAsAsync<PagedResponse<ExpenseResponse>>("/api/expense")).Items);
    }

    [Fact]
    public async Task Expense_ListIsPagedAndFiltered()
    {
        await _client.AuthenticateAsync();

        for (var amount = 1; amount <= 3; amount++)
        {
            await _client.CreateExpenseAsync(amount);
        }

        var page = await _client.GetAsAsync<PagedResponse<ExpenseResponse>>(
            "/api/expense?page=2&pageSize=2&endDate=2026-12-31&paymentMethod=Pix");
        var empty = await _client.GetAsAsync<PagedResponse<ExpenseResponse>>("/api/expense?paymentMethod=Cash");

        Assert.Single(page.Items);
        Assert.Equal(3, page.TotalItems);
        Assert.Equal(2, page.TotalPages);
        Assert.Empty(empty.Items);
    }

    [Fact]
    public async Task InvalidExpense_ReturnsValidationProblem()
    {
        await _client.AuthenticateAsync();

        var response = await _client.PostAsJsonAsync("/api/expense", new { description = "", amount = 0 }, Token);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Reports_ReflectNewDataAfterCaching()
    {
        await _client.AuthenticateAsync();
        await _client.CreateExpenseAsync(100);
        var before = await _client.GetAsAsync<MonthlyBalanceResponse>($"/api/report/balance?{Period}");

        var income = await _client.PostAsJsonAsync(
            "/api/income", new SaveIncomeRequest("Salary", 1000, new DateTime(2026, 12, 5)), Token);
        income.EnsureSuccessStatusCode();
        var after = await _client.GetAsAsync<MonthlyBalanceResponse>($"/api/report/balance?{Period}");
        var categories = await _client.GetAsAsync<List<CategoryTotalResponse>>($"/api/report/categories?{Period}");

        Assert.Equal(-100, before.Balance);
        Assert.Equal(900, after.Balance);
        Assert.Equal(100, Assert.Single(categories).Total);
    }

    [Fact]
    public async Task ExceededBudget_EventuallyCreatesAlert()
    {
        await _client.AuthenticateAsync();
        var request = new CreateBudgetRequest(ApiClientExtensions.FoodCategoryId, 2026, 12, 100);
        (await _client.PostAsJsonAsync("/api/budget", request, Token)).EnsureSuccessStatusCode();
        var duplicated = await _client.PostAsJsonAsync("/api/budget", request, Token);
        await _client.CreateExpenseAsync(150);

        var alerts = await WaitForAlertsAsync();
        var alert = Assert.Single(alerts);
        var details = await _client.GetAsAsync<BudgetAlertResponse>($"/api/budgetalert/{alert.BudgetAlertId}");
        var comparison = await _client.GetAsAsync<List<BudgetComparisonResponse>>($"/api/report/budgets?{Period}");

        Assert.Equal(HttpStatusCode.Conflict, duplicated.StatusCode);
        Assert.Equal(150, alert.Spent);
        Assert.Equal("Food", details.Category);
        Assert.Equal(-50, Assert.Single(comparison).Remaining);
    }

    [Fact]
    public async Task Category_RulesAreEnforced()
    {
        await _client.AuthenticateAsync();
        var sharedUrl = $"/api/category/{ApiClientExtensions.FoodCategoryId}";

        var created = await _client.PostAsJsonAsync("/api/category", new SaveCategoryRequest("Pets"), Token);
        var duplicated = await _client.PostAsJsonAsync("/api/category", new SaveCategoryRequest("pets"), Token);
        var deletedShared = await _client.DeleteAsync(sharedUrl, Token);
        var categories = await _client.GetAsAsync<List<CategoryResponse>>("/api/category");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, duplicated.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, deletedShared.StatusCode);
        Assert.Contains(categories, category => category is { Name: "Pets", IsShared: false });
    }

    [Fact]
    public async Task UserList_IsRestrictedToAdmin()
    {
        await _client.AuthenticateAsync();
        var forbidden = await _client.GetAsync("/api/user", Token);

        await _client.LoginAsync(ApiFactory.AdminEmail, ApiFactory.AdminPassword);
        var allowed = await _client.GetAsync("/api/user", Token);

        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
        Assert.DoesNotContain("password", await allowed.Content.ReadAsStringAsync(Token), StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData(2, HttpStatusCode.OK, 3)]
    [InlineData(10, HttpStatusCode.ServiceUnavailable, 4)]
    public async Task Convert_RetriesExchangeRateService(int failures, HttpStatusCode expected, int expectedCalls)
    {
        using var handler = new FakeExchangeRateHandler(failures);
        await using var factory = _factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services =>
            services.AddHttpClient<IExchangeRateClient, ExchangeRateClient>()
                .ConfigurePrimaryHttpMessageHandler(() => handler)));
        var client = factory.CreateClient();
        await client.AuthenticateAsync();
        var expense = await client.CreateExpenseAsync(100);

        var response = await client.GetAsync($"/api/expense/{expense.ExpenseId}/convert?currency=USD", Token);

        Assert.Equal(expected, response.StatusCode);
        Assert.Equal(expectedCalls, handler.Calls);
    }

    [Fact]
    public async Task Grpc_ReturnsSummaryOnlyWithToken()
    {
        await _client.AuthenticateAsync();
        await _client.CreateExpenseAsync(100);
        using var channel = GrpcChannel.ForAddress(
            _factory.Server.BaseAddress,
            new GrpcChannelOptions { HttpHandler = _factory.Server.CreateHandler() });
        var summary = new FinancialSummary.FinancialSummaryClient(channel);
        var headers = new Metadata { { "Authorization", _client.DefaultRequestHeaders.Authorization!.ToString() } };

        var reply = await summary.GetMonthlySummaryAsync(
            new MonthlySummaryRequest { Year = 2026, Month = 12 }, headers, cancellationToken: Token);
        var invalid = await Assert.ThrowsAsync<RpcException>(async () => await summary.GetMonthlySummaryAsync(
            new MonthlySummaryRequest { Year = 2026, Month = 13 }, headers, cancellationToken: Token));
        var anonymous = await Assert.ThrowsAsync<RpcException>(async () => await summary.GetMonthlySummaryAsync(
            new MonthlySummaryRequest { Year = 2026, Month = 12 }, cancellationToken: Token));

        Assert.Equal("100.00", reply.TotalExpense);
        Assert.Equal("Food", Assert.Single(reply.Categories).Category);
        Assert.Equal(StatusCode.InvalidArgument, invalid.StatusCode);
        Assert.Equal(StatusCode.Unauthenticated, anonymous.StatusCode);
    }

    [Fact]
    public async Task GraphQL_ReturnsDataOnlyWithToken()
    {
        var query = new { query = "{ expenses { totalItems items { description } } }" };
        var anonymous = await (await _client.PostAsJsonAsync("/graphql", query, Token)).Content.ReadAsStringAsync(Token);

        await _client.AuthenticateAsync();
        await _client.CreateExpenseAsync(100);
        var authenticated = await (await _client.PostAsJsonAsync("/graphql", query, Token)).Content.ReadAsStringAsync(Token);

        Assert.Contains("AUTH_NOT_AUTHENTICATED", anonymous);
        Assert.Contains("Market", authenticated);
    }

    private async Task<List<BudgetAlertResponse>> WaitForAlertsAsync()
    {
        for (var attempt = 0; attempt < 40; attempt++)
        {
            var alerts = await _client.GetAsAsync<List<BudgetAlertResponse>>("/api/budgetalert");

            if (alerts.Count > 0)
            {
                return alerts;
            }

            await Task.Delay(500, Token);
        }

        return [];
    }
}
