using Fiap.FinancialManagement.Application.DTOs;
using Fiap.FinancialManagement.Application.Exceptions;
using Fiap.FinancialManagement.Application.Interfaces;
using Fiap.FinancialManagement.Application.Mappings;
using Fiap.FinancialManagement.Domain.Entities;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace Fiap.FinancialManagement.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;
    private readonly ICacheService _cacheService;
    private readonly IValidator<SaveCategoryRequest> _validator;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(
        ICategoryRepository categoryRepository,
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        ICacheService cacheService,
        IValidator<SaveCategoryRequest> validator,
        ILogger<CategoryService> logger)
    {
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
        _cacheService = cacheService;
        _validator = validator;
        _logger = logger;
    }

    public async Task<IReadOnlyCollection<CategoryResponse>> ListAsync(CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId;

        var shared = await _cacheService.GetOrCreateAsync(
            CacheScopes.SharedCategories,
            "all",
            async () => ToResponses(await _categoryRepository.ListSharedAsync(cancellationToken)));

        var owned = await _cacheService.GetOrCreateAsync(
            CacheScopes.Categories(userId),
            "all",
            async () => ToResponses(await _categoryRepository.ListByUserAsync(userId, cancellationToken)));

        return shared.Concat(owned).OrderBy(category => category.Name).ToList();
    }

    public async Task<CategoryResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await GetVisibleAsync(id, cancellationToken);
        return category.ToResponse();
    }

    public Task<CategoryResponse> CreateAsync(SaveCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var userId = _currentUser.UserId;
        return AddAsync(request, userId, CacheScopes.Categories(userId), cancellationToken);
    }

    public Task<CategoryResponse> CreateSharedAsync(SaveCategoryRequest request, CancellationToken cancellationToken = default)
    {
        return AddAsync(request, null, CacheScopes.SharedCategories, cancellationToken);
    }

    public async Task<CategoryResponse> UpdateAsync(Guid id, SaveCategoryRequest request, CancellationToken cancellationToken = default)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var category = await GetOwnedAsync(id, cancellationToken);
        var name = request.Name.Trim();

        if (!string.Equals(category.Name, name, StringComparison.OrdinalIgnoreCase))
        {
            await EnsureNameIsAvailableAsync(name, category.UserId, cancellationToken);
        }

        category.Rename(name);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        InvalidateOwned();

        return category.ToResponse();
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await GetOwnedAsync(id, cancellationToken);

        if (await _categoryRepository.IsInUseAsync(id, cancellationToken))
        {
            throw new ConflictException("Category is in use and cannot be deleted.");
        }

        _categoryRepository.Remove(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        InvalidateOwned();

        _logger.LogInformation("Category {CategoryId} deleted", id);
    }

    private async Task<CategoryResponse> AddAsync(
        SaveCategoryRequest request,
        Guid? userId,
        string cacheScope,
        CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);
        await EnsureNameIsAvailableAsync(request.Name.Trim(), userId, cancellationToken);

        var category = new Category(request.Name, userId);

        _categoryRepository.Add(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        _cacheService.Invalidate(cacheScope);

        _logger.LogInformation("Category {CategoryId} created", category.CategoryId);

        return category.ToResponse();
    }

    private async Task EnsureNameIsAvailableAsync(string name, Guid? userId, CancellationToken cancellationToken)
    {
        if (await _categoryRepository.NameExistsAsync(name, userId, cancellationToken))
        {
            throw new ConflictException("A category with this name already exists.");
        }
    }

    private async Task<Category> GetVisibleAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _categoryRepository.GetVisibleAsync(id, _currentUser.UserId, cancellationToken)
            ?? throw new NotFoundException("Category not found.");
    }

    private async Task<Category> GetOwnedAsync(Guid id, CancellationToken cancellationToken)
    {
        var category = await GetVisibleAsync(id, cancellationToken);

        if (category.IsShared)
        {
            throw new ConflictException("Shared categories cannot be changed.");
        }

        return category;
    }

    private void InvalidateOwned()
    {
        _cacheService.Invalidate(CacheScopes.Categories(_currentUser.UserId));
        _cacheService.Invalidate(CacheScopes.Reports(_currentUser.UserId));
    }

    private static List<CategoryResponse> ToResponses(IReadOnlyCollection<Category> categories)
    {
        return categories.Select(category => category.ToResponse()).ToList();
    }
}
