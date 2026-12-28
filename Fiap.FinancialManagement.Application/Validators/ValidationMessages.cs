using FluentValidation;

namespace Fiap.FinancialManagement.Application.Validators;

public static class ValidationMessages
{
    public static string GetSummary(this ValidationException exception)
    {
        return string.Join(" ", exception.Errors.Select(error => error.ErrorMessage));
    }
}
