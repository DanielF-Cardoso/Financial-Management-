using FluentValidation;

namespace Fiap.FinancialManagement.Application.Validators;

public static class RuleExtensions
{
    private const decimal MaxAmount = 999_999_999_999.99m;

    public static IRuleBuilderOptions<T, decimal> ValidAmount<T>(this IRuleBuilder<T, decimal> rule)
    {
        return rule.GreaterThan(0).LessThanOrEqualTo(MaxAmount).PrecisionScale(14, 2, true);
    }

    public static IRuleBuilderOptions<T, DateTime> ValidDate<T>(this IRuleBuilder<T, DateTime> rule)
    {
        return rule.InclusiveBetween(new DateTime(2000, 1, 1), new DateTime(2100, 12, 31, 23, 59, 59));
    }
}
