using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using backend.Application.DTOs;
using backend.Application.Exceptions;
using backend.Application.Interfaces;
using backend.Application.Mappings;
using backend.Domain.Entities;

namespace backend.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IAppDbContext _dbContext;
    private readonly IActivityLogService _activityLogService;
    private readonly IValidator<CreateCategoryRequest> _createValidator;
    private readonly IValidator<UpdateCategoryRequest> _updateValidator;

    public CategoryService(
        ICategoryRepository categoryRepository,
        IAppDbContext dbContext,
        IActivityLogService activityLogService,
        IValidator<CreateCategoryRequest> createValidator,
        IValidator<UpdateCategoryRequest> updateValidator)
    {
        _categoryRepository = categoryRepository;
        _dbContext = dbContext;
        _activityLogService = activityLogService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    public async Task<CategoryResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(id, cancellationToken);
        if (category == null)
            throw new NotFoundException("Category not found.");

        return category.ToResponse();
    }

    public async Task<List<CategoryResponse>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _categoryRepository.GetAllAsync(cancellationToken);
        return categories.Select(c => c.ToResponse()).ToList();
    }

    public async Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var validationResult = await _createValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            throw new Exceptions.ValidationException(errors);
        }

        var exists = await _categoryRepository.ExistsByNameAsync(request.Name, cancellationToken);
        if (exists)
            throw new BadRequestException("Category name already exists.");

        using var transaction = await _dbContext.BeginTransactionAsync(cancellationToken);
        try
        {
            var category = new Category
            {
                Name = request.Name,
                Description = request.Description
            };

            _categoryRepository.Add(category);
            await _dbContext.SaveChangesAsync(cancellationToken);

            await _activityLogService.LogAsync("Category Created", $"Category '{category.Name}' was created successfully.", null, cancellationToken);

            await transaction.CommitAsync(cancellationToken);
            return category.ToResponse();
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<CategoryResponse> UpdateAsync(Guid id, UpdateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var validationResult = await _updateValidator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            throw new Exceptions.ValidationException(errors);
        }

        var category = await _categoryRepository.GetByIdAsync(id, cancellationToken);
        if (category == null)
            throw new NotFoundException("Category not found.");

        var nameExists = await _categoryRepository.ExistsByNameExcludeIdAsync(request.Name, id, cancellationToken);
        if (nameExists)
            throw new BadRequestException("Another category with this name already exists.");

        using var transaction = await _dbContext.BeginTransactionAsync(cancellationToken);
        try
        {
            category.Name = request.Name;
            category.Description = request.Description;

            _categoryRepository.Update(category);
            await _dbContext.SaveChangesAsync(cancellationToken);

            await _activityLogService.LogAsync("Category Updated", $"Category '{category.Name}' was updated.", null, cancellationToken);

            await transaction.CommitAsync(cancellationToken);
            return category.ToResponse();
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await _categoryRepository.GetByIdAsync(id, cancellationToken);
        if (category == null)
            throw new NotFoundException("Category not found.");

        using var transaction = await _dbContext.BeginTransactionAsync(cancellationToken);
        try
        {
            _categoryRepository.Remove(category);
            await _dbContext.SaveChangesAsync(cancellationToken);

            await _activityLogService.LogAsync("Category Deleted", $"Category '{category.Name}' was deleted.", null, cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
