using Fiap.FinancialManagement.Domain.Exceptions;
using Fiap.FinancialManagement.Domain.ValueObjects;

namespace Fiap.FinancialManagement.Domain.Common;

public static class Guard
{
    public static string Required(string? value, string fieldName, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new DomainException($"{fieldName} is required.");
        }

        var trimmed = value.Trim();

        if (trimmed.Length > maxLength)
        {
            throw new DomainException($"{fieldName} must have at most {maxLength} characters.");
        }

        return trimmed;
    }

    public static Guid Required(Guid value, string fieldName)
    {
        if (value == Guid.Empty)
        {
            throw new DomainException($"{fieldName} is required.");
        }

        return value;
    }

    public static Money Positive(Money amount, string fieldName)
    {
        if (amount.Value <= 0)
        {
            throw new DomainException($"{fieldName} must be greater than zero.");
        }

        return amount;
    }
}
