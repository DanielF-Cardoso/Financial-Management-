namespace Fiap.FinancialManagement.Domain.Common;

public interface IDomainEvent
{
    DateTime OccurredAt { get; }
}
