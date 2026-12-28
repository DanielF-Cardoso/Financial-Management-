using Fiap.FinancialManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fiap.FinancialManagement.Infrastructure.Persistence.Configurations;

public class BudgetConfiguration : IEntityTypeConfiguration<Budget>
{
    public void Configure(EntityTypeBuilder<Budget> builder)
    {
        builder.HasKey(budget => budget.BudgetId);
        builder.Property(budget => budget.BudgetId).ValueGeneratedNever();
        builder.ComplexProperty(budget => budget.Limit, limit => limit.ConfigureMoney("Limit"));
        builder.HasIndex(budget => new { budget.UserId, budget.CategoryId, budget.Year, budget.Month }).IsUnique();
        builder.HasOne(budget => budget.Category).WithMany().HasForeignKey(budget => budget.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany().HasForeignKey(budget => budget.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.Ignore(budget => budget.DomainEvents);
    }
}
