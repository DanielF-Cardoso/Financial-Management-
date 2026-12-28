using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Domain.Entities;
using FluentValidation;

namespace Fiap.FinancialManagement.Application.Validators;

public class SaveExpenseRequestValidator : AbstractValidator<SaveExpenseRequest>
{
    public SaveExpenseRequestValidator()
    {
        RuleFor(request => request.Description).NotEmpty().MaximumLength(Expense.DescriptionMaxLength);
        RuleFor(request => request.Amount).ValidAmount();
        RuleFor(request => request.Date).ValidDate();
        RuleFor(request => request.PaymentMethod).IsInEnum();
        RuleFor(request => request.CategoryId).NotEmpty();
    }
}
