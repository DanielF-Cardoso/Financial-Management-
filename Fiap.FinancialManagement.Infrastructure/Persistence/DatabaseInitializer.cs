using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Domain.Entities;
using Fiap.FinancialManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Fiap.FinancialManagement.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    public static async Task InitializeDatabaseAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<FinancialDbContext>();

        await context.Database.MigrateAsync();

        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        var email = configuration["AdminUser:Email"];
        var password = configuration["AdminUser:Password"];

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            return;
        }

        if (await context.Users.AnyAsync(user => user.Role == UserRole.Admin))
        {
            return;
        }

        var passwordService = scope.ServiceProvider.GetRequiredService<IPasswordService>();
        var admin = new User("Administrator", email, UserRole.Admin);
        admin.SetPasswordHash(passwordService.Hash(admin, password));

        context.Users.Add(admin);
        await context.SaveChangesAsync();
    }
}
