using System.Text.Json;
using System.Text.Json.Serialization;
using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Domain.Enums;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Fiap.FinancialManagement.Api.Swagger;

public class ExampleSchemaFilter : ISchemaFilter
{
    private static readonly Guid FoodCategoryId = new("a0000000-0000-0000-0000-000000000003");
    private static readonly Guid SampleId = new("5f0c8f5e-3f0e-4a53-9a0e-0d6f5f3c1b11");
    private static readonly DateTime SampleDate = new(2026, 12, 20);

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private static readonly Dictionary<Type, object> Examples = new object[]
    {
        new RegisterUserRequest("Mary Smith", "mary@example.com", "Password123"),
        new LoginRequest("mary@example.com", "Password123"),
        new SaveCategoryRequest("Pets"),
        new SaveExpenseRequest("Supermarket", 250.90m, SampleDate, PaymentMethod.Pix, FoodCategoryId),
        new SaveIncomeRequest("Salary", 5000m, SampleDate),
        new CreateBudgetRequest(FoodCategoryId, 2026, 12, 800m),
        new UpdateBudgetRequest(1000m),
        new ExpenseResponse(
            SampleId, "Supermarket", 250.90m, "BRL", PaymentMethod.Pix, SampleDate, FoodCategoryId, "Food", SampleDate, null),
        new MonthlyBalanceResponse(2026, 12, 5000m, 250.90m, 4749.10m),
        new CategoryTotalResponse(FoodCategoryId, "Food", 250.90m),
        new BudgetComparisonResponse(SampleId, "Food", 800m, 250.90m, 549.10m)
    }.ToDictionary(example => example.GetType());

    public void Apply(IOpenApiSchema schema, SchemaFilterContext context)
    {
        if (schema is OpenApiSchema target && Examples.TryGetValue(context.Type, out var example))
        {
            target.Example = JsonSerializer.SerializeToNode(example, example.GetType(), JsonOptions);
        }
    }
}
