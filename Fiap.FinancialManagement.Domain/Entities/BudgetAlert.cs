using Fiap.FinancialManagement.Domain.Common;
using Fiap.FinancialManagement.Domain.Exceptions;
using Fiap.FinancialManagement.Domain.ValueObjects;

namespace Fiap.FinancialManagement.Domain.Entities;

public class BudgetAlert : AggregateRoot
{
    public Guid BudgetAlertId { get; private set; }
    public Guid UserId { get; private set; }
    public Guid BudgetId { get; private set; }
    public virtual Budget Budget { get; private set; } = null!;
    public Money Limit { get; private set; } = null!;
    public Money Spent { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    protected BudgetAlert()
    {
    }

    public BudgetAlert(Budget budget, Money spent)
    {
        BudgetAlertId = Guid.NewGuid();
        UserId = budget.UserId;
        BudgetId = budget.BudgetId;
        Budget = budget;
        CreatedAt = DateTime.UtcNow;
        SetAmounts(budget, spent);
    }

    public void Refresh(Budget budget, Money spent)
    {
        SetAmounts(budget, spent);
        UpdatedAt = DateTime.UtcNow;
    }

    private void SetAmounts(Budget budget, Money spent)
    {
        if (!budget.IsExceededBy(spent))
        {
            throw new DomainException("An alert requires an exceeded budget.");
        }

        Limit = budget.Limit;
        Spent = spent;
    }
}
