using Fiap.FinancialManagement.Domain.Common;
using Fiap.FinancialManagement.Domain.ValueObjects;

namespace Fiap.FinancialManagement.Domain.Entities;

public class Income : AggregateRoot
{
    public const int DescriptionMaxLength = 200;

    public Guid IncomeId { get; private set; }
    public Guid UserId { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public Money Amount { get; private set; } = null!;
    public DateTime Date { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    protected Income()
    {
    }

    public Income(Guid userId, string description, Money amount, DateTime date)
    {
        IncomeId = Guid.NewGuid();
        UserId = Guard.Required(userId, nameof(UserId));
        CreatedAt = DateTime.UtcNow;
        SetDetails(description, amount, date);
    }

    public void Update(string description, Money amount, DateTime date)
    {
        SetDetails(description, amount, date);
        UpdatedAt = DateTime.UtcNow;
    }

    private void SetDetails(string description, Money amount, DateTime date)
    {
        Description = Guard.Required(description, nameof(Description), DescriptionMaxLength);
        Amount = Guard.Positive(amount, nameof(Amount));
        Date = date;
    }
}
