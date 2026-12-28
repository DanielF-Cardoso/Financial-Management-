using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Application.Validators;
using Fiap.FinancialManagement.Domain.Enums;

namespace Fiap.FinancialManagement.UnitTests.Application;

public class ValidatorTests
{
    [Theory]
    [InlineData("short1A", false)]
    [InlineData("password123", false)]
    [InlineData("PASSWORD123", false)]
    [InlineData("PasswordOnly", false)]
    [InlineData("Password123", true)]
    public void RegisterUser_ValidatesPassword(string password, bool expected)
    {
        var request = new RegisterUserRequest("Mary", "mary@example.com", password);

        Assert.Equal(expected, new RegisterUserRequestValidator().Validate(request).IsValid);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(10.123, false)]
    [InlineData(10.12, true)]
    public void SaveExpense_ValidatesAmount(decimal amount, bool expected)
    {
        var request = new SaveExpenseRequest(
            "Market", amount, new DateTime(2026, 12, 20), PaymentMethod.Pix, Guid.NewGuid());

        Assert.Equal(expected, new SaveExpenseRequestValidator().Validate(request).IsValid);
    }

    [Fact]
    public void SaveExpense_RejectsUnknownPaymentMethod()
    {
        var request = new SaveExpenseRequest(
            "Market", 10, new DateTime(2026, 12, 20), (PaymentMethod)99, Guid.NewGuid());

        Assert.False(new SaveExpenseRequestValidator().Validate(request).IsValid);
    }

    [Theory]
    [InlineData(0, 20, false)]
    [InlineData(1, 101, false)]
    [InlineData(1, 100, true)]
    public void PeriodFilter_ValidatesPaging(int page, int pageSize, bool expected)
    {
        Assert.Equal(expected, new PeriodFilterValidator().Validate(new ExpenseFilter(page, pageSize)).IsValid);
    }

    [Fact]
    public void PeriodFilter_RejectsInvertedPeriod()
    {
        var filter = new IncomeFilter(StartDate: new DateTime(2026, 12, 2), EndDate: new DateTime(2026, 12, 1));

        Assert.False(new PeriodFilterValidator().Validate(filter).IsValid);
    }
}
