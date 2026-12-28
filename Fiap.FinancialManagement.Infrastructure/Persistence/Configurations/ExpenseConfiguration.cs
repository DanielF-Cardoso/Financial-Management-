using Fiap.FinancialManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fiap.FinancialManagement.Infrastructure.Persistence.Configurations;

public class ExpenseConfiguration : IEntityTypeConfiguration<Expense>
{
    public void Configure(EntityTypeBuilder<Expense> builder)
    {
        builder.HasKey(expense => expense.ExpenseId);
        builder.Property(expense => expense.ExpenseId).ValueGeneratedNever();
        builder.Property(expense => expense.Description).HasMaxLength(Expense.DescriptionMaxLength);
        builder.Property(expense => expense.PaymentMethod).HasConversion<string>().HasMaxLength(20);
        builder.ComplexProperty(expense => expense.Amount, amount => amount.ConfigureMoney("Amount"));
        builder.HasIndex(expense => new { expense.UserId, expense.Date });
        builder.HasOne(expense => expense.Category).WithMany().HasForeignKey(expense => expense.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<User>().WithMany().HasForeignKey(expense => expense.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.Ignore(expense => expense.DomainEvents);
    }
}
