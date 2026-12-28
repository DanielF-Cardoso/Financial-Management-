using System.Text;
using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Infrastructure.Caching;
using Fiap.FinancialManagement.Infrastructure.ExternalServices;
using Fiap.FinancialManagement.Infrastructure.Persistence;
using Fiap.FinancialManagement.Infrastructure.Persistence.Outbox;
using Fiap.FinancialManagement.Infrastructure.Persistence.Repositories;
using Fiap.FinancialManagement.Infrastructure.Security;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Polly;

namespace Fiap.FinancialManagement.Infrastructure.DependencyInjection;

public static class InfrastructureDependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddPersistence(configuration);
        services.AddSecurity(configuration);
        services.AddExchangeRateClient(configuration);

        services.AddMemoryCache();
        services.AddSingleton<ICacheService, MemoryCacheService>();

        return services;
    }

    private static void AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("FinancialManagement");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string FinancialManagement is missing.");
        }

        services.AddDbContext<FinancialDbContext>(options => options
            .UseSqlServer(connectionString)
            .UseLazyLoadingProxies());

        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<FinancialDbContext>());
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IExpenseRepository, ExpenseRepository>();
        services.AddScoped<IIncomeRepository, IncomeRepository>();
        services.AddScoped<IBudgetRepository, BudgetRepository>();
        services.AddScoped<IBudgetAlertRepository, BudgetAlertRepository>();
        services.AddScoped<IReportRepository>(_ => new ReportRepository(connectionString));

        services.AddHostedService<OutboxProcessor>();
        services.AddHealthChecks().AddDbContextCheck<FinancialDbContext>("database");
    }

    private static void AddSecurity(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();

        if (options.SecretKey.Length < JwtOptions.SecretKeyMinLength)
        {
            throw new InvalidOperationException(
                $"Jwt:SecretKey must have at least {JwtOptions.SecretKeyMinLength} characters.");
        }

        services.AddSingleton(options);
        services.AddSingleton<ITokenService, TokenService>();
        services.AddSingleton<IPasswordService, PasswordService>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(bearer =>
            {
                bearer.MapInboundClaims = false;
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = options.Issuer,
                    ValidAudience = options.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SecretKey)),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = JwtRegisteredClaimNames.Sub,
                    RoleClaimType = TokenService.RoleClaim
                };
            });

        services.AddAuthorization();
    }

    private static void AddExchangeRateClient(this IServiceCollection services, IConfiguration configuration)
    {
        var baseUrl = configuration["ExchangeRate:BaseUrl"]
            ?? throw new InvalidOperationException("ExchangeRate:BaseUrl is missing.");

        services.AddHttpClient<IExchangeRateClient, ExchangeRateClient>(client => client.BaseAddress = new Uri(baseUrl))
            .AddResilienceHandler("exchangerate", pipeline => pipeline
                .AddTimeout(TimeSpan.FromSeconds(15))
                .AddRetry(new HttpRetryStrategyOptions
                {
                    MaxRetryAttempts = 3,
                    Delay = TimeSpan.FromMilliseconds(300),
                    BackoffType = DelayBackoffType.Exponential,
                    UseJitter = true
                })
                .AddCircuitBreaker(new HttpCircuitBreakerStrategyOptions
                {
                    FailureRatio = 0.5,
                    MinimumThroughput = 10,
                    SamplingDuration = TimeSpan.FromSeconds(30),
                    BreakDuration = TimeSpan.FromSeconds(15)
                })
                .AddTimeout(TimeSpan.FromSeconds(4)));
    }
}
