using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Application.Services;
using Fiap.FinancialManagement.Domain.Entities;
using Fiap.FinancialManagement.Domain.ValueObjects;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace Fiap.FinancialManagement.UnitTests.Application;

public class BudgetAlertServiceTests
{
    private readonly IBudgetAlertRepository _alertRepository = Substitute.For<IBudgetAlertRepository>();
    private readonly IBudgetRepository _budgetRepository = Substitute.For<IBudgetRepository>();
    private readonly IExpenseRepository _expenseRepository = Substitute.For<IExpenseRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly Budget _budget = new(Guid.NewGuid(), new Category("Food"), 2026, 12, new Money(100));
    private readonly BudgetAlertService _service;

    public BudgetAlertServiceTests()
    {
        _budgetRepository
            .GetByPeriodAsync(_budget.UserId, _budget.CategoryId, 2026, 12, Arg.Any<CancellationToken>())
            .Returns(_budget);

        _service = new BudgetAlertService(
            _alertRepository,
            _budgetRepository,
            _expenseRepository,
            _unitOfWork,
            Substitute.For<ICurrentUser>(),
            NullLogger<BudgetAlertService>.Instance);
    }

    [Fact]
    public async Task EvaluateAsync_CreatesAlertWhenBudgetIsExceeded()
    {
        SetSpent(150);

        await EvaluateAsync();

        _alertRepository.Received(1).Add(Arg.Is<BudgetAlert>(alert => alert.Spent.Value == 150));
    }

    [Fact]
    public async Task EvaluateAsync_DoesNothingWithinLimit()
    {
        SetSpent(100);

        await EvaluateAsync();

        _alertRepository.DidNotReceiveWithAnyArgs().Add(null!);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task EvaluateAsync_RefreshesExistingAlert()
    {
        var alert = new BudgetAlert(_budget, new Money(120));
        _alertRepository.GetByBudgetAsync(_budget.BudgetId, Arg.Any<CancellationToken>()).Returns(alert);
        SetSpent(180);

        await EvaluateAsync();

        Assert.Equal(180, alert.Spent.Value);
        _alertRepository.DidNotReceiveWithAnyArgs().Add(null!);
    }

    private void SetSpent(decimal value)
    {
        _expenseRepository
            .GetTotalAsync(_budget.UserId, _budget.CategoryId, 2026, 12, Arg.Any<CancellationToken>())
            .Returns(new Money(value));
    }

    private Task EvaluateAsync()
    {
        return _service.EvaluateAsync(
            _budget.UserId, _budget.CategoryId, 2026, 12, TestContext.Current.CancellationToken);
    }
}
