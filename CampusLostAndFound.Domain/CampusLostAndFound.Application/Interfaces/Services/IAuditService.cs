namespace CampusLostAndFound.Application.Interfaces.Services;

public interface IAuditService
{
    Task LogAsync(string action, string entityType, string? entityId, string? userId, string? details);
}
