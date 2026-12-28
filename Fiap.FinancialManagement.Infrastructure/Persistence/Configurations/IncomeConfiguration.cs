using Fiap.FinancialManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fiap.FinancialManagement.Infrastructure.Persistence.Configurations;

public class IncomeConfiguration : IEntityTypeConfiguration<Income>
{
    public void Configure(EntityTypeBuilder<Income> builder)
    {
        builder.HasKey(income => income.IncomeId);
        builder.Property(income => income.IncomeId).ValueGeneratedNever();
        builder.Property(income => income.Description).HasMaxLength(Income.DescriptionMaxLength);
        builder.ComplexProperty(income => income.Amount, amount => amount.ConfigureMoney("Amount"));
        builder.HasIndex(income => new { income.UserId, income.Date });
        builder.HasOne<User>().WithMany().HasForeignKey(income => income.UserId).OnDelete(DeleteBehavior.Restrict);
        builder.Ignore(income => income.DomainEvents);
    }
}
