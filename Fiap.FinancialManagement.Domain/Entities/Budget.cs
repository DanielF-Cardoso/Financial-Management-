using Fiap.FinancialManagement.Domain.Common;
using Fiap.FinancialManagement.Domain.Events;
using Fiap.FinancialManagement.Domain.Exceptions;
using Fiap.FinancialManagement.Domain.ValueObjects;

namespace Fiap.FinancialManagement.Domain.Entities;

public class Budget : AggregateRoot
{
    public const int MinYear = 2000;
    public const int MaxYear = 2100;

    public Guid BudgetId { get; private set; }
    public Guid UserId { get; private set; }
    public Guid CategoryId { get; private set; }
    public virtual Category Category { get; private set; } = null!;
    public int Year { get; private set; }
    public int Month { get; private set; }
    public Money Limit { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    protected Budget()
    {
    }

    public Budget(Guid userId, Category category, int year, int month, Money limit)
    {
        if (!category.IsShared && category.UserId != userId)
        {
            throw new DomainException("Category does not belong to the user.");
        }

        if (year is < MinYear or > MaxYear)
        {
            throw new DomainException($"Year must be between {MinYear} and {MaxYear}.");
        }

        if (month is < 1 or > 12)
        {
            throw new DomainException("Month must be between 1 and 12.");
        }

        BudgetId = Guid.NewGuid();
        UserId = Guard.Required(userId, nameof(UserId));
        CategoryId = category.CategoryId;
        Category = category;
        Year = year;
        Month = month;
        CreatedAt = DateTime.UtcNow;
        SetLimit(limit);
    }

    public void ChangeLimit(Money limit)
    {
        SetLimit(limit);
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsExceededBy(Money spent)
    {
        return spent.IsGreaterThan(Limit);
    }

    private void SetLimit(Money limit)
    {
        Limit = Guard.Positive(limit, nameof(Limit));

        AddDomainEvent(new BudgetLimitDefinedEvent(
            BudgetId, UserId, CategoryId, Year, Month, DateTime.UtcNow));
    }
}
