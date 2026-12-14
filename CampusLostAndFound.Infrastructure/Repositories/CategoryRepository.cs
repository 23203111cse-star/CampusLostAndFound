using CampusLostAndFound.Application.Interfaces.Repositories;
using CampusLostAndFound.Domain.Entities;
using CampusLostAndFound.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusLostAndFound.Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly LostAndFoundDbContext _dbContext;

    public CategoryRepository(LostAndFoundDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Category>> GetAllAsync()
    {
        return await _dbContext.Categories.OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(Guid id)
    {
        return await _dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task AddAsync(Category category)
    {
        await _dbContext.Categories.AddAsync(category);
    }

    public Task UpdateAsync(Category category)
    {
        _dbContext.Categories.Update(category);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _dbContext.SaveChangesAsync();
    }
}
