using Fiap.FinancialManagement.Application.DTOs;
using FluentValidation;

namespace Fiap.FinancialManagement.Application.Validators;

public class PeriodFilterValidator : AbstractValidator<IPeriodFilter>
{
    public PeriodFilterValidator()
    {
        RuleFor(filter => filter.Page).InclusiveBetween(1, 100_000);
        RuleFor(filter => filter.PageSize).InclusiveBetween(1, 100);
        RuleFor(filter => filter.EndDate)
            .GreaterThanOrEqualTo(filter => filter.StartDate)
            .When(filter => filter.StartDate.HasValue && filter.EndDate.HasValue);
    }
}
