using Fiap.FinancialManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fiap.FinancialManagement.Infrastructure.Persistence.Configurations;

public class BudgetAlertConfiguration : IEntityTypeConfiguration<BudgetAlert>
{
    public void Configure(EntityTypeBuilder<BudgetAlert> builder)
    {
        builder.HasKey(alert => alert.BudgetAlertId);
        builder.Property(alert => alert.BudgetAlertId).ValueGeneratedNever();
        builder.ComplexProperty(alert => alert.Limit, limit => limit.ConfigureMoney("Limit"));
        builder.ComplexProperty(alert => alert.Spent, spent => spent.ConfigureMoney("Spent"));
        builder.HasIndex(alert => alert.BudgetId).IsUnique();
        builder.HasOne(alert => alert.Budget).WithMany().HasForeignKey(alert => alert.BudgetId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<User>().WithMany().HasForeignKey(alert => alert.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.Ignore(alert => alert.DomainEvents);
    }
}
