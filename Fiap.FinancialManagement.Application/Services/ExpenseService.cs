using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Application.Exceptions;
using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Application.Mappings;
using Fiap.FinancialManagement.Domain.Entities;
using Fiap.FinancialManagement.Domain.ValueObjects;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Fiap.FinancialManagement.Application.Services;

public class ExpenseService : IExpenseService
{
    private readonly IExpenseRepository _expenseRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly ICacheService _cacheService;
    private readonly IExchangeRateClient _exchangeRateClient;
    private readonly IValidator<SaveExpenseRequest> _validator;
    private readonly IValidator<IPeriodFilter> _filterValidator;
    private readonly ILogger<ExpenseService> _logger;

    public ExpenseService(
        IExpenseRepository expenseRepository,
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        ICacheService cacheService,
        IExchangeRateClient exchangeRateClient,
        IValidator<SaveExpenseRequest> validator,
        IValidator<IPeriodFilter> filterValidator,
        ILogger<ExpenseService> logger)
    {
        _expenseRepository = expenseRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _cacheService = cacheService;
        _exchangeRateClient = exchangeRateClient;
        _validator = validator;
        _filterValidator = filterValidator;
        _logger = logger;
    }

    public async Task<PagedResponse<ExpenseResponse>> ListAsync(ExpenseFilter filter, CancellationToken cancellationToken = default)
    {
        await _filterValidator.ValidateAndThrowAsync(filter, cancellationToken);

        var result = await _expenseRepository.ListAsync(_currentUser.UserId, filter, cancellationToken);

        return new PagedResponse<ExpenseResponse>(
            result.Items.Select(expense => expense.ToResponse()).ToList(),
            filter.Page,
            filter.PageSize,
            result.TotalItems);
    }

    public async Task<ExpenseResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var expense = await GetOwnedAsync(id, cancellationToken);
        return expense.ToResponse();
    }

    public async Task<ConvertedExpenseResponse> ConvertAsync(Guid id, string currency, CancellationToken cancellationToken = default)
    {
        var expense = await GetOwnedAsync(id, cancellationToken);
        var original = expense.Amount;
        var target = new Money(0, currency).Currency;

        var rate = target == original.Currency
            ? 1m
            : await _cacheService.GetOrCreateAsync(
                CacheScopes.ExchangeRates,
                $"{original.Currency}:{target}",
                () => _exchangeRateClient.GetRateAsync(original.Currency, target, cancellationToken));

        var converted = original.ConvertTo(target, rate);

        return new ConvertedExpenseResponse(
            expense.ExpenseId,
            original.Value,
            original.Currency,
            converted.Value,
            converted.Currency,
            rate);
    }

    public async Task<ExpenseResponse> CreateAsync(SaveExpenseRequest request, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var category = await GetCategoryAsync(request.CategoryId, cancellationToken);

        var expense = new Expense(
            _currentUser.UserId,
            request.Description,
            new Money(request.Amount),
            request.Date,
            category,
            request.PaymentMethod);

        _expenseRepository.Add(expense);
        await SaveAsync(cancellationToken);

        _logger.LogInformation("Expense {ExpenseId} created", expense.ExpenseId);

        return expense.ToResponse();
    }

    public async Task<ExpenseResponse> UpdateAsync(Guid id, SaveExpenseRequest request, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var expense = await GetOwnedAsync(id, cancellationToken);
        var category = await GetCategoryAsync(request.CategoryId, cancellationToken);

        expense.Update(
            request.Description,
            new Money(request.Amount),
            request.Date,
            category,
            request.PaymentMethod);

        await SaveAsync(cancellationToken);

        _logger.LogInformation("Expense {ExpenseId} updated", id);

        return expense.ToResponse();
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var expense = await GetOwnedAsync(id, cancellationToken);

        _expenseRepository.Remove(expense);
        await SaveAsync(cancellationToken);

        _logger.LogInformation("Expense {ExpenseId} deleted", id);
    }

    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        _cacheService.Invalidate(CacheScopes.Reports(_currentUser.UserId));
    }

    private async Task<Expense> GetOwnedAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _expenseRepository.GetByIdAsync(id, _currentUser.UserId, cancellationToken)
            ?? throw new NotFoundException("Expense not found.");
    }

    private async Task<Category> GetCategoryAsync(Guid categoryId, CancellationToken cancellationToken)
    {
        return await _categoryRepository.GetVisibleAsync(categoryId, _currentUser.UserId, cancellationToken)
            ?? throw new NotFoundException("Category not found.");
    }
}
