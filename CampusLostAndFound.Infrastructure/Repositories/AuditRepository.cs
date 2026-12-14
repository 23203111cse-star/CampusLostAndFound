using CampusLostAndFound.Application.Interfaces.Repositories;
using CampusLostAndFound.Domain.Entities;
using CampusLostAndFound.Infrastructure.Data;

namespace CampusLostAndFound.Infrastructure.Repositories;

public class AuditRepository : IAuditRepository
{
    private readonly LostAndFoundDbContext _dbContext;

    public AuditRepository(LostAndFoundDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(AuditLog log)
    {
        await _dbContext.AuditLogs.AddAsync(log);
    }

    public async Task SaveChangesAsync()
    {
        await _dbContext.SaveChangesAsync();
    }
}
