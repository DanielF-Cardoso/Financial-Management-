using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Domain.Entities;
using FluentValidation;

namespace Fiap.FinancialManagement.Application.Validators;

public class SaveIncomeRequestValidator : AbstractValidator<SaveIncomeRequest>
{
    public SaveIncomeRequestValidator()
    {
        RuleFor(request => request.Description).NotEmpty().MaximumLength(Income.DescriptionMaxLength);
        RuleFor(request => request.Amount).ValidAmount();
        RuleFor(request => request.Date).ValidDate();
    }
}
