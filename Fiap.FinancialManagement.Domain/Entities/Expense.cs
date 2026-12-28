using Fiap.FinancialManagement.Domain.Common;
using Fiap.FinancialManagement.Domain.Enums;
using Fiap.FinancialManagement.Domain.Events;
using Fiap.FinancialManagement.Domain.Exceptions;
using Fiap.FinancialManagement.Domain.ValueObjects;

namespace Fiap.FinancialManagement.Domain.Entities;

public class Expense : AggregateRoot
{
    public const int DescriptionMaxLength = 200;

    public Guid ExpenseId { get; private set; }
    public Guid UserId { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public Money Amount { get; private set; } = null!;
    public DateTime Date { get; private set; }
    public Guid CategoryId { get; private set; }
    public virtual Category Category { get; private set; } = null!;
    public PaymentMethod PaymentMethod { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    protected Expense()
    {
    }

    public Expense(
        Guid userId,
        string description,
        Money amount,
        DateTime date,
        Category category,
        PaymentMethod paymentMethod)
    {
        ExpenseId = Guid.NewGuid();
        UserId = Guard.Required(userId, nameof(UserId));
        CreatedAt = DateTime.UtcNow;
        SetDetails(description, amount, date, category, paymentMethod);
    }

    public void Update(
        string description,
        Money amount,
        DateTime date,
        Category category,
        PaymentMethod paymentMethod)
    {
        SetDetails(description, amount, date, category, paymentMethod);
        UpdatedAt = DateTime.UtcNow;
    }

    private void SetDetails(
        string description,
        Money amount,
        DateTime date,
        Category category,
        PaymentMethod paymentMethod)
    {
        if (!category.IsShared && category.UserId != UserId)
        {
            throw new DomainException("Category does not belong to the user.");
        }

        if (!Enum.IsDefined(paymentMethod))
        {
            throw new DomainException("Payment method is invalid.");
        }

        Description = Guard.Required(description, nameof(Description), DescriptionMaxLength);
        Amount = Guard.Positive(amount, nameof(Amount));
        Date = date;
        CategoryId = category.CategoryId;
        Category = category;
        PaymentMethod = paymentMethod;

        AddDomainEvent(new ExpenseRecordedEvent(
            ExpenseId, UserId, CategoryId, Date.Year, Date.Month, DateTime.UtcNow));
    }
}
