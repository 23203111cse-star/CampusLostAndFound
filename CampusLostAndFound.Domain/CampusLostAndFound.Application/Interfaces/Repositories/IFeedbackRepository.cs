using CampusLostAndFound.Domain.Entities;

namespace CampusLostAndFound.Application.Interfaces.Repositories;

public interface IFeedbackRepository
{
    Task AddAsync(FeedbackEntry entry);
    Task<FeedbackEntry?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<FeedbackEntry>> GetAllAsync();
    void Remove(FeedbackEntry entry);
    Task SaveChangesAsync();
}
