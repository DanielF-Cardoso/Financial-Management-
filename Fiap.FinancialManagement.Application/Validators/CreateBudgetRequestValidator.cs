using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Domain.Entities;
using FluentValidation;

namespace Fiap.FinancialManagement.Application.Validators;

public class CreateBudgetRequestValidator : AbstractValidator<CreateBudgetRequest>
{
    public CreateBudgetRequestValidator()
    {
        RuleFor(request => request.CategoryId).NotEmpty();
        RuleFor(request => request.Year).InclusiveBetween(Budget.MinYear, Budget.MaxYear);
        RuleFor(request => request.Month).InclusiveBetween(1, 12);
        RuleFor(request => request.Limit).ValidAmount();
    }
}
