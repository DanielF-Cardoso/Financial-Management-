using Fiap.FinancialManagement.Domain.Exceptions;

namespace Fiap.FinancialManagement.Domain.ValueObjects;

public record Money
{
    public const string DefaultCurrency = "BRL";

    public decimal Value { get; private init; }
    public string Currency { get; private init; }

    public Money(decimal value, string currency = DefaultCurrency)
    {
        if (value < 0)
        {
            throw new DomainException("Money cannot be negative.");
        }

        if (string.IsNullOrWhiteSpace(currency) || currency.Length != 3 || !currency.All(char.IsAsciiLetter))
        {
            throw new DomainException("Currency must be a three letter ISO code.");
        }

        Value = decimal.Round(value, 2, MidpointRounding.AwayFromZero);
        Currency = currency.ToUpperInvariant();
    }

    public bool IsGreaterThan(Money other)
    {
        if (Currency != other.Currency)
        {
            throw new DomainException("Money values must have the same currency.");
        }

        return Value > other.Value;
    }

    public Money ConvertTo(string currency, decimal rate)
    {
        if (rate <= 0)
        {
            throw new DomainException("Exchange rate must be greater than zero.");
        }

        return new Money(Value * rate, currency);
    }
}
