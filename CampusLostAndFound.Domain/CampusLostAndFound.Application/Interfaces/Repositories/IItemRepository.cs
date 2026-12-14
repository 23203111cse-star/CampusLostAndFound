using CampusLostAndFound.Domain.Entities;

namespace CampusLostAndFound.Application.Interfaces.Repositories;

public interface IItemRepository
{
    Task<ItemPost?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<ItemPost>> SearchAsync(string? keyword, Guid? categoryId, int? status, int? itemType);
    Task<IReadOnlyList<ItemPost>> GetAllAsync();
    Task AddAsync(ItemPost item);
    Task UpdateAsync(ItemPost item);
    Task SaveChangesAsync();
}
