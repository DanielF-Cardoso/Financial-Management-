using Fiap.FinancialManagement.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Fiap.FinancialManagement.Infrastructure.Persistence.Configurations;

public static class MoneyConfiguration
{
    public static void ConfigureMoney(this ComplexPropertyBuilder<Money> builder, string columnName)
    {
        builder.Property(money => money.Value).HasColumnName(columnName).HasPrecision(18, 2);
        builder.Property(money => money.Currency).HasColumnName($"{columnName}Currency").HasMaxLength(3).IsFixedLength().IsUnicode(false);
    }
}
