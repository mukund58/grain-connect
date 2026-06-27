using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using backend.Application.Interfaces;
using backend.Domain.Entities;

namespace backend.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly IAppDbContext _dbContext;

    public CategoryRepository(IAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Category?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Categories
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<List<Category>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Categories
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Categories
            .AnyAsync(c => c.Name.ToLower() == name.ToLower(), cancellationToken);
    }

    public async Task<bool> ExistsByNameExcludeIdAsync(string name, Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbContext.Categories
            .AnyAsync(c => c.Id != id && c.Name.ToLower() == name.ToLower(), cancellationToken);
    }

    public void Add(Category category)
    {
        _dbContext.Categories.Add(category);
    }

    public void Update(Category category)
    {
        _dbContext.Categories.Update(category);
    }

    public void Remove(Category category)
    {
        _dbContext.Categories.Remove(category);
    }
}
