using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Application.Exceptions;
using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Application.Mappings;
using Fiap.FinancialManagement.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Fiap.FinancialManagement.Application.Services;

public class BudgetAlertService : IBudgetAlertService
{
    private readonly IBudgetAlertRepository _budgetAlertRepository;
    private readonly IBudgetRepository _budgetRepository;
    private readonly IExpenseRepository _expenseRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly ILogger<BudgetAlertService> _logger;

    public BudgetAlertService(
        IBudgetAlertRepository budgetAlertRepository,
        IBudgetRepository budgetRepository,
        IExpenseRepository expenseRepository,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        ILogger<BudgetAlertService> logger)
    {
        _budgetAlertRepository = budgetAlertRepository;
        _budgetRepository = budgetRepository;
        _expenseRepository = expenseRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<BudgetAlertResponse>> ListAsync(CancellationToken cancellationToken = default)
    {
        var alerts = await _budgetAlertRepository.ListAsync(_currentUser.UserId, cancellationToken);
        return alerts.Select(alert => alert.ToResponse()).ToList();
    }

    public async Task<BudgetAlertResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var alert = await _budgetAlertRepository.GetByIdAsync(id, _currentUser.UserId, cancellationToken)
            ?? throw new NotFoundException("Budget alert not found.");

        return alert.ToResponse();
    }

    public async Task EvaluateAsync(
        Guid userId,
        Guid categoryId,
        int year,
        int month,
        CancellationToken cancellationToken = default)
    {
        var budget = await _budgetRepository.GetByPeriodAsync(userId, categoryId, year, month, cancellationToken);

        if (budget is null)
        {
            return;
        }

        var spent = await _expenseRepository.GetTotalAsync(userId, categoryId, year, month, cancellationToken);

        if (!budget.IsExceededBy(spent))
        {
            return;
        }

        var alert = await _budgetAlertRepository.GetByBudgetAsync(budget.BudgetId, cancellationToken);

        if (alert is null)
        {
            _budgetAlertRepository.Add(new BudgetAlert(budget, spent));
        }
        else
        {
            alert.Refresh(budget, spent);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogWarning(
            "Budget {BudgetId} exceeded with {Spent} spent of {Limit}",
            budget.BudgetId, spent.Value, budget.Limit.Value);
    }
}
