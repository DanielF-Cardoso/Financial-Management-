using Fiap.FinancialManagement.Domain.Entities;
using Fiap.FinancialManagement.Domain.Enums;
using Fiap.FinancialManagement.Domain.Events;
using Fiap.FinancialManagement.Domain.Exceptions;
using Fiap.FinancialManagement.Domain.ValueObjects;

namespace Fiap.FinancialManagement.UnitTests.Domain;

public class ExpenseTests
{
    private static readonly Guid UserId = Guid.NewGuid();
    private static readonly DateTime Date = new(2026, 12, 20);

    [Fact]
    public void Constructor_RaisesExpenseRecordedEvent()
    {
        var category = new Category("Food");

        var expense = Create(category: category);

        var recorded = Assert.IsType<ExpenseRecordedEvent>(Assert.Single(expense.DomainEvents));
        Assert.Equal(expense.ExpenseId, recorded.ExpenseId);
        Assert.Equal(category.CategoryId, recorded.CategoryId);
        Assert.Equal(2026, recorded.Year);
        Assert.Equal(12, recorded.Month);
    }

    [Fact]
    public void Constructor_RejectsZeroAmount()
    {
        Assert.Throws<DomainException>(() => Create(amount: 0));
    }

    [Fact]
    public void Constructor_RejectsEmptyDescription()
    {
        Assert.Throws<DomainException>(() => Create(description: " "));
    }

    [Fact]
    public void Constructor_RejectsCategoryFromAnotherUser()
    {
        Assert.Throws<DomainException>(() => Create(category: new Category("Pets", Guid.NewGuid())));
    }

    [Fact]
    public void Update_ChangesDetailsAndSetsUpdatedAt()
    {
        var expense = Create();

        expense.Update("Cinema", new Money(40), Date.AddDays(1), new Category("Entertainment"), PaymentMethod.Cash);

        Assert.Equal("Cinema", expense.Description);
        Assert.Equal(new Money(40), expense.Amount);
        Assert.Equal(PaymentMethod.Cash, expense.PaymentMethod);
        Assert.NotNull(expense.UpdatedAt);
    }

    private static Expense Create(string description = "Market", decimal amount = 10, Category? category = null)
    {
        return new Expense(
            UserId, description, new Money(amount), Date, category ?? new Category("Food"), PaymentMethod.Pix);
    }
}
