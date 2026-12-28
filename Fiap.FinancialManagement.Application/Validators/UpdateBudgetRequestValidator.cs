using Fiap.FinancialManagement.Application.DTOs;
using FluentValidation;

namespace Fiap.FinancialManagement.Application.Validators;

public class UpdateBudgetRequestValidator : AbstractValidator<UpdateBudgetRequest>
{
    public UpdateBudgetRequestValidator()
    {
        RuleFor(request => request.Limit).ValidAmount();
    }
}
