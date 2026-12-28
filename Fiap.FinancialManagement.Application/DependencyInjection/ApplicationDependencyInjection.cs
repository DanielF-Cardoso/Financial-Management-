using System.Globalization;
using Fiap.FinancialManagement.Application.EventHandlers;
using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Application.Services;
using Fiap.FinancialManagement.Domain.Events;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Fiap.FinancialManagement.Application.DependencyInjection;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        ValidatorOptions.Global.LanguageManager.Culture = CultureInfo.GetCultureInfo("en");
        services.AddValidatorsFromAssembly(typeof(ApplicationDependencyInjection).Assembly);

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<IExpenseService, ExpenseService>();
        services.AddScoped<IIncomeService, IncomeService>();
        services.AddScoped<IBudgetService, BudgetService>();
        services.AddScoped<IBudgetAlertService, BudgetAlertService>();
        services.AddScoped<IReportService, ReportService>();

        services.AddScoped<IDomainEventHandler<ExpenseRecordedEvent>, ExpenseRecordedEventHandler>();
        services.AddScoped<IDomainEventHandler<BudgetLimitDefinedEvent>, BudgetLimitDefinedEventHandler>();

        return services;
    }
}
