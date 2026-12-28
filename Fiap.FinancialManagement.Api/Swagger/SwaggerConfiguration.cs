using Microsoft.OpenApi;

namespace Fiap.FinancialManagement.Api.Swagger;

public static class SwaggerConfiguration
{
    private const string SchemeName = "Bearer";

    public static IServiceCollection AddSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();

        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Financial Management API",
                Version = "v1",
                Description = "Expenses, incomes, budgets and reports. Log in and use the token in the Authorize button."
            });

            options.AddSecurityDefinition(SchemeName, new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Paste only the access token."
            });

            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference(SchemeName, document)] = []
            });

            options.SchemaFilter<ExampleSchemaFilter>();
        });

        return services;
    }
}
