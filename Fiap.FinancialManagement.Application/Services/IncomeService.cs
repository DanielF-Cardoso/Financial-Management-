using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Application.Exceptions;
using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Application.Mappings;
using Fiap.FinancialManagement.Domain.Entities;
using Fiap.FinancialManagement.Domain.ValueObjects;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Fiap.FinancialManagement.Application.Services;

public class IncomeService : IIncomeService
{
    private readonly IIncomeRepository _incomeRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly ICacheService _cacheService;
    private readonly IValidator<SaveIncomeRequest> _validator;
    private readonly IValidator<IPeriodFilter> _filterValidator;
    private readonly ILogger<IncomeService> _logger;

    public IncomeService(
        IIncomeRepository incomeRepository,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        ICacheService cacheService,
        IValidator<SaveIncomeRequest> validator,
        IValidator<IPeriodFilter> filterValidator,
        ILogger<IncomeService> logger)
    {
        _incomeRepository = incomeRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _cacheService = cacheService;
        _validator = validator;
        _filterValidator = filterValidator;
        _logger = logger;
    }

    public async Task<PagedResponse<IncomeResponse>> ListAsync(IncomeFilter filter, CancellationToken cancellationToken = default)
    {
        await _filterValidator.ValidateAndThrowAsync(filter, cancellationToken);

        var result = await _incomeRepository.ListAsync(_currentUser.UserId, filter, cancellationToken);

        return new PagedResponse<IncomeResponse>(
            result.Items.Select(income => income.ToResponse()).ToList(),
            filter.Page,
            filter.PageSize,
            result.TotalItems);
    }

    public async Task<IncomeResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var income = await GetOwnedAsync(id, cancellationToken);
        return income.ToResponse();
    }

    public async Task<IncomeResponse> CreateAsync(SaveIncomeRequest request, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var income = new Income(
            _currentUser.UserId,
            request.Description,
            new Money(request.Amount),
            request.Date);

        _incomeRepository.Add(income);
        await SaveAsync(cancellationToken);

        _logger.LogInformation("Income {IncomeId} created", income.IncomeId);

        return income.ToResponse();
    }

    public async Task<IncomeResponse> UpdateAsync(Guid id, SaveIncomeRequest request, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var income = await GetOwnedAsync(id, cancellationToken);

        income.Update(request.Description, new Money(request.Amount), request.Date);
        await SaveAsync(cancellationToken);

        _logger.LogInformation("Income {IncomeId} updated", id);

        return income.ToResponse();
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var income = await GetOwnedAsync(id, cancellationToken);

        _incomeRepository.Remove(income);
        await SaveAsync(cancellationToken);

        _logger.LogInformation("Income {IncomeId} deleted", id);
    }

    private async Task SaveAsync(CancellationToken cancellationToken)
    {
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        _cacheService.Invalidate(CacheScopes.Reports(_currentUser.UserId));
    }

    private async Task<Income> GetOwnedAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _incomeRepository.GetByIdAsync(id, _currentUser.UserId, cancellationToken)
            ?? throw new NotFoundException("Income not found.");
    }
}
