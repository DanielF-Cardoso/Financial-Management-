using Fiap.FinancialManagement.Domain.Exceptions;
using Fiap.FinancialManagement.Domain.ValueObjects;

namespace Fiap.FinancialManagement.UnitTests.Domain;

public class MoneyTests
{
    [Fact]
    public void Constructor_NormalizesValueAndCurrency()
    {
        var money = new Money(10.005m, "usd");

        Assert.Equal(10.01m, money.Value);
        Assert.Equal("USD", money.Currency);
    }

    [Fact]
    public void Constructor_RejectsNegativeValue()
    {
        Assert.Throws<DomainException>(() => new Money(-1));
    }

    [Theory]
    [InlineData("")]
    [InlineData("BR")]
    [InlineData("REAL")]
    [InlineData("B1L")]
    public void Constructor_RejectsInvalidCurrency(string currency)
    {
        Assert.Throws<DomainException>(() => new Money(1, currency));
    }

    [Fact]
    public void Equality_ComparesByValue()
    {
        Assert.Equal(new Money(10), new Money(10m, "BRL"));
    }

    [Fact]
    public void IsGreaterThan_RejectsDifferentCurrencies()
    {
        Assert.Throws<DomainException>(() => new Money(2).IsGreaterThan(new Money(1, "USD")));
    }

    [Fact]
    public void ConvertTo_AppliesRate()
    {
        Assert.Equal(new Money(20, "USD"), new Money(100).ConvertTo("USD", 0.2m));
    }
}
