using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Application.Exceptions;
using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Application.Services;
using Fiap.FinancialManagement.Application.Validators;
using Fiap.FinancialManagement.Domain.Entities;
using Fiap.FinancialManagement.Domain.Enums;
using Fiap.FinancialManagement.Domain.ValueObjects;
using FluentValidation;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace Fiap.FinancialManagement.UnitTests.Application;

public class ExpenseServiceTests
{
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Category _category = new("Food");
    private readonly IExpenseRepository _expenseRepository = Substitute.For<IExpenseRepository>();
    private readonly ICategoryRepository _categoryRepository = Substitute.For<ICategoryRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly ICurrentUser _currentUser = Substitute.For<ICurrentUser>();
    private readonly ICacheService _cacheService = Substitute.For<ICacheService>();
    private readonly IExchangeRateClient _exchangeRateClient = Substitute.For<IExchangeRateClient>();
    private readonly ExpenseService _service;

    public ExpenseServiceTests()
    {
        _currentUser.UserId.Returns(_userId);
        _categoryRepository.GetVisibleAsync(_category.CategoryId, _userId, Arg.Any<CancellationToken>()).Returns(_category);

        _service = new ExpenseService(
            _expenseRepository,
            _categoryRepository,
            _unitOfWork,
            _currentUser,
            _cacheService,
            _exchangeRateClient,
            new SaveExpenseRequestValidator(),
            new PeriodFilterValidator(),
            NullLogger<ExpenseService>.Instance);
    }

    [Fact]
    public async Task CreateAsync_SavesExpenseAndInvalidatesReports()
    {
        var response = await _service.CreateAsync(CreateRequest(), TestContext.Current.CancellationToken);

        Assert.Equal("Food", response.Category);
        _expenseRepository.Received(1).Add(Arg.Is<Expense>(expense => expense.UserId == _userId));
        await _unitOfWork.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
        _cacheService.Received(1).Invalidate(CacheScopes.Reports(_userId));
    }

    [Fact]
    public async Task CreateAsync_DoesNotSaveInvalidRequest()
    {
        await Assert.ThrowsAsync<ValidationException>(
            () => _service.CreateAsync(CreateRequest() with { Amount = 0 }, TestContext.Current.CancellationToken));

        await _unitOfWork.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_RejectsUnknownCategory()
    {
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.CreateAsync(CreateRequest() with { CategoryId = Guid.NewGuid() }, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task GetByIdAsync_ThrowsWhenExpenseDoesNotExist()
    {
        await Assert.ThrowsAsync<NotFoundException>(
            () => _service.GetByIdAsync(Guid.NewGuid(), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task ConvertAsync_DoesNotCallServiceForSameCurrency()
    {
        var expense = new Expense(
            _userId, "Market", new Money(100), new DateTime(2026, 12, 20), _category, PaymentMethod.Pix);
        _expenseRepository.GetByIdAsync(expense.ExpenseId, _userId, Arg.Any<CancellationToken>()).Returns(expense);

        var response = await _service.ConvertAsync(expense.ExpenseId, "brl", TestContext.Current.CancellationToken);

        Assert.Equal(100, response.ConvertedAmount);
        await _exchangeRateClient.DidNotReceiveWithAnyArgs().GetRateAsync("", "", TestContext.Current.CancellationToken);
    }

    private SaveExpenseRequest CreateRequest()
    {
        return new SaveExpenseRequest(
            "Market", 100, new DateTime(2026, 12, 20), PaymentMethod.Pix, _category.CategoryId);
    }
}
