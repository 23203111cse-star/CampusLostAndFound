using CampusLostAndFound.Application.Interfaces.Repositories;
using CampusLostAndFound.Domain.Entities;
using CampusLostAndFound.Domain.Enums;
using CampusLostAndFound.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusLostAndFound.Infrastructure.Repositories;

public class ItemRepository : IItemRepository
{
    private readonly LostAndFoundDbContext _dbContext;

    public ItemRepository(LostAndFoundDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ItemPost?> GetByIdAsync(Guid id)
    {
        return await _dbContext.ItemPosts
            .Include(i => i.Images)
            .Include(i => i.Category)
            .Include(i => i.StatusHistory)
            .Include(i => i.ArchivedRecord)
            .FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<IReadOnlyList<ItemPost>> SearchAsync(string? keyword, Guid? categoryId, int? status, int? itemType)
    {
        var query = _dbContext.ItemPosts
            .Include(i => i.Images)
            .Include(i => i.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(i => i.Title.Contains(keyword) || (i.Description ?? string.Empty).Contains(keyword));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(i => i.CategoryId == categoryId);
        }

        if (status.HasValue)
        {
            query = query.Where(i => i.Status == (ItemStatus)status.Value);
        }

        if (itemType.HasValue)
        {
            query = query.Where(i => i.ItemType == (ItemType)itemType.Value);
        }

        return await query.OrderByDescending(i => i.CreatedAt).ToListAsync();
    }

    public async Task<IReadOnlyList<ItemPost>> GetAllAsync()
    {
        return await _dbContext.ItemPosts
            .Include(i => i.Images)
            .Include(i => i.Category)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();
    }

    public async Task AddAsync(ItemPost item)
    {
        await _dbContext.ItemPosts.AddAsync(item);
    }

    public Task UpdateAsync(ItemPost item)
    {
        // Entity was loaded from this context — change tracker handles it automatically.
        // Calling .Update() on a tracked entity causes DbUpdateConcurrencyException.
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync()
    {
        await _dbContext.SaveChangesAsync();
    }
}
