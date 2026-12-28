using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Domain.Events;

namespace Fiap.FinancialManagement.Application.EventHandlers;

public class BudgetLimitDefinedEventHandler : IDomainEventHandler<BudgetLimitDefinedEvent>
{
    private readonly IBudgetAlertService _budgetAlertService;

    public BudgetLimitDefinedEventHandler(IBudgetAlertService budgetAlertService)
    {
        _budgetAlertService = budgetAlertService;
    }

    public Task HandleAsync(BudgetLimitDefinedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        return _budgetAlertService.EvaluateAsync(
            domainEvent.UserId,
            domainEvent.CategoryId,
            domainEvent.Year,
            domainEvent.Month,
            cancellationToken);
    }
}
