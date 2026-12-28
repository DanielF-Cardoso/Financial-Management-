using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Domain.Entities;
using FluentValidation;

namespace Fiap.FinancialManagement.Application.Validators;

public class ReportPeriodRequestValidator : AbstractValidator<ReportPeriodRequest>
{
    public ReportPeriodRequestValidator()
    {
        RuleFor(request => request.Year).InclusiveBetween(Budget.MinYear, Budget.MaxYear);
        RuleFor(request => request.Month).InclusiveBetween(1, 12);
    }
}
