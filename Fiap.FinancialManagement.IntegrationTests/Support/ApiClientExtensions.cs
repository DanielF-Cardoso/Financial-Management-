using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Domain.Enums;

namespace Fiap.FinancialManagement.IntegrationTests.Support;

public static class ApiClientExtensions
{
    public static readonly Guid FoodCategoryId = new("a0000000-0000-0000-0000-000000000003");

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    public static async Task AuthenticateAsync(this HttpClient client)
    {
        var email = $"{Guid.NewGuid():N}@example.com";
        var register = await client.PostAsJsonAsync("/api/auth/register", new RegisterUserRequest("Mary", email, "Password123"));
        register.EnsureSuccessStatusCode();
        await client.LoginAsync(email, "Password123");
    }

    public static async Task LoginAsync(this HttpClient client, string email, string password)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new LoginRequest(email, password));
        var token = await response.ReadAsync<TokenResponse>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token.AccessToken);
    }

    public static async Task<ExpenseResponse> CreateExpenseAsync(this HttpClient client, decimal amount)
    {
        var request = new SaveExpenseRequest(
            "Market", amount, new DateTime(2026, 12, 31, 23, 30, 0), PaymentMethod.Pix, FoodCategoryId);

        var response = await client.PostAsJsonAsync("/api/expense", request);
        return await response.ReadAsync<ExpenseResponse>();
    }

    public static async Task<T> GetAsAsync<T>(this HttpClient client, string url)
    {
        return await (await client.GetAsync(url)).ReadAsync<T>();
    }

    public static async Task<T> ReadAsync<T>(this HttpResponseMessage response)
    {
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<T>(JsonOptions))!;
    }
}
