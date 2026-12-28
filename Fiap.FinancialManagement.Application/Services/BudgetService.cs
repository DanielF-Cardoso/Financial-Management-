using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Application.Exceptions;
using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Application.Mappings;
using Fiap.FinancialManagement.Domain.Entities;
using Fiap.FinancialManagement.Domain.ValueObjects;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Fiap.FinancialManagement.Application.Services;

public class BudgetService : IBudgetService
{
    private readonly IBudgetRepository _budgetRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly ICacheService _cacheService;
    private readonly IValidator<CreateBudgetRequest> _createValidator;
    private readonly IValidator<UpdateBudgetRequest> _updateValidator;
    private readonly ILogger<BudgetService> _logger;

    public BudgetService(
        IBudgetRepository budgetRepository,
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        ICacheService cacheService,
        IValidator<CreateBudgetRequest> createValidator,
        IValidator<UpdateBudgetRequest> updateValidator,
        ILogger<BudgetService> logger)
    {
        _budgetRepository = budgetRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _cacheService = cacheService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<BudgetResponse>> ListAsync(CancellationToken cancellationToken = default)
    {
        var budgets = await _budgetRepository.ListAsync(_currentUser.UserId, cancellationToken);
        return budgets.Select(budget => budget.ToResponse()).ToList();
    }

    public async Task<BudgetResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var budget = await GetOwnedAsync(id, cancellationToken);
        return budget.ToResponse();
    }

    public async Task<BudgetResponse> CreateAsync(CreateBudgetRequest request, CancellationToken cancellationToken = default)
    {
        await _createValidator.ValidateAndThrowAsync(request, cancellationToken);

        var userId = _currentUser.UserId;

        var category = await _categoryRepository.GetVisibleAsync(request.CategoryId, userId, cancellationToken)
            ?? throw new NotFoundException("Category not found.");

        var existing = await _budgetRepository.GetByPeriodAsync(
            userId, request.CategoryId, request.Year, request.Month, cancellationToken);

        if (existing is not null)
        {
            throw new ConflictException("A budget already exists for this category and period.");
        }

        var budget = new Budget(userId, category, request.Year, request.Month, new Money(request.Limit));

        _budgetRepository.Add(budget);
        await SaveAsync(cancellationToken);

        _logger.LogInformation("Budget {BudgetId} created", budget.BudgetId);

        return budget.ToResponse();
    }

    public async Task<BudgetResponse> UpdateAsync(Guid id, UpdateBudgetRequest request, CancellationToken cancellationToken = default)
    {
        await _updateValidator.ValidateAndThrowAsync(request, cancellationToken);

        var budget = await GetOwnedAsync(id, cancellationToken);

        budget.ChangeLimit(new Money(request.Limit));
        await SaveAsync(cancellationToken);

        _logger.LogInformation("Budget {BudgetId} updated", id);

        return budget.ToResponse();
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var budget = await GetOwnedAsync(id, cancellationToken);

        _budgetRepository.Remove(budget);
        await SaveAsync(cancellationToken);

        _logger.LogInformation("Budget {BudgetId} deleted", id);
    }

    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        _cacheService.Invalidate(CacheScopes.Reports(_currentUser.UserId));
    }

    private async Task<Budget> GetOwnedAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _budgetRepository.GetByIdAsync(id, _currentUser.UserId, cancellationToken)
            ?? throw new NotFoundException("Budget not found.");
    }
}
