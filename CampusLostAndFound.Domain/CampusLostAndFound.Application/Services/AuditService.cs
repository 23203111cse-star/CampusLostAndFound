using CampusLostAndFound.Application.Interfaces.Repositories;
using CampusLostAndFound.Application.Interfaces.Services;
using CampusLostAndFound.Domain.Entities;

namespace CampusLostAndFound.Application.Services;

public class AuditService : IAuditService
{
    private readonly IAuditRepository _auditRepository;

    public AuditService(IAuditRepository auditRepository)
    {
        _auditRepository = auditRepository;
    }

    public async Task LogAsync(string action, string entityType, string? entityId, string? userId, string? details)
    {
        var log = new AuditLog
        {
            Action = action,
            EntityType = entityType,
            EntityId = entityId,
            UserId = userId,
            Details = details,
            Timestamp = DateTime.UtcNow
        };

        await _auditRepository.AddAsync(log);
        await _auditRepository.SaveChangesAsync();
    }
}
