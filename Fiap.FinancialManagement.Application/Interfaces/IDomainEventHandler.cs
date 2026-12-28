using Fiap.FinancialManagement.Domain.Common;

namespace Fiap.FinancialManagement.Application.Interfaces;

public interface IDomainEventHandler<in T> where T : IDomainEvent
{
    Task HandleAsync(T domainEvent, CancellationToken cancellationToken = default);
}
