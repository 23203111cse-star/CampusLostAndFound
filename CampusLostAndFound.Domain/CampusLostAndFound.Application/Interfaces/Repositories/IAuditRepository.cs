using CampusLostAndFound.Domain.Entities;

namespace CampusLostAndFound.Application.Interfaces.Repositories;

public interface IAuditRepository
{
    Task AddAsync(AuditLog log);
    Task SaveChangesAsync();
}
