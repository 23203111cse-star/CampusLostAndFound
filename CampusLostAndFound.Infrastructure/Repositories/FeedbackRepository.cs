using CampusLostAndFound.Application.Interfaces.Repositories;
using CampusLostAndFound.Domain.Entities;
using CampusLostAndFound.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusLostAndFound.Infrastructure.Repositories;

public class FeedbackRepository : IFeedbackRepository
{
    private readonly LostAndFoundDbContext _dbContext;

    public FeedbackRepository(LostAndFoundDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(FeedbackEntry entry)
    {
        await _dbContext.Set<FeedbackEntry>().AddAsync(entry);
    }

    public async Task<FeedbackEntry?> GetByIdAsync(Guid id)
    {
        return await _dbContext.Set<FeedbackEntry>().FirstOrDefaultAsync(f => f.Id == id);
    }

    public async Task<IReadOnlyList<FeedbackEntry>> GetAllAsync()
    {
        return await _dbContext.Set<FeedbackEntry>()
            .AsNoTracking()
            .OrderByDescending(f => f.CreatedAt)
            .ToListAsync();
    }

    public void Remove(FeedbackEntry entry)
    {
        _dbContext.Set<FeedbackEntry>().Remove(entry);
    }

    public async Task SaveChangesAsync()
    {
        await _dbContext.SaveChangesAsync();
    }
}
