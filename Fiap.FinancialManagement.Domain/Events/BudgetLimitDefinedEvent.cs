using Fiap.FinancialManagement.Domain.Common;

namespace Fiap.FinancialManagement.Domain.Events;

public record BudgetLimitDefinedEvent(
    Guid BudgetId,
    Guid UserId,
    Guid CategoryId,
    int Year,
    int Month,
    DateTime OccurredAt) : IDomainEvent;
