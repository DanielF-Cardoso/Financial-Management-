using Fiap.FinancialManagement.Domain.Entities;
using Fiap.FinancialManagement.Domain.Exceptions;
using Fiap.FinancialManagement.Domain.ValueObjects;

namespace Fiap.FinancialManagement.UnitTests.Domain;

public class BudgetTests
{
    [Theory]
    [InlineData(99.99, false)]
    [InlineData(100, false)]
    [InlineData(100.01, true)]
    public void IsExceededBy_ComparesSpentWithLimit(decimal spent, bool expected)
    {
        Assert.Equal(expected, Create().IsExceededBy(new Money(spent)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void Constructor_RejectsInvalidMonth(int month)
    {
        Assert.Throws<DomainException>(() => Create(month));
    }

    [Fact]
    public void Alert_RequiresExceededBudget()
    {
        Assert.Throws<DomainException>(() => new BudgetAlert(Create(), new Money(100)));
    }

    private static Budget Create(int month = 12)
    {
        return new Budget(Guid.NewGuid(), new Category("Food"), 2026, month, new Money(100));
    }
}
