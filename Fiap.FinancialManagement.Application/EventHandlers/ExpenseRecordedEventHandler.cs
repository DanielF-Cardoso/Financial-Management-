using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Domain.Events;

namespace Fiap.FinancialManagement.Application.EventHandlers;

public class ExpenseRecordedEventHandler : IDomainEventHandler<ExpenseRecordedEvent>
{
    private readonly IBudgetAlertService _budgetAlertService;

    public ExpenseRecordedEventHandler(IBudgetAlertService budgetAlertService)
    {
        _budgetAlertService = budgetAlertService;
    }

    public Task HandleAsync(ExpenseRecordedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        return _budgetAlertService.EvaluateAsync(
            domainEvent.UserId,
            domainEvent.CategoryId,
            domainEvent.Year,
            domainEvent.Month,
            cancellationToken);
    }
}
