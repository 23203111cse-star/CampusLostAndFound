using CampusLostAndFound.Application.Items;

namespace CampusLostAndFound.Application.Interfaces.Services;

public interface IItemService
{
    Task<ItemDto> CreateAsync(ItemCreateDto dto, string ownerId);
    Task<ItemDto?> UpdateAsync(ItemUpdateDto dto, string ownerId, bool canManageAny = false);
    Task<ItemDto?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<ItemDto>> SearchAsync(ItemSearchDto search);
    Task<bool> CloseAsync(Guid id, string closedById, string? reason, bool canManageAny = false);
    Task<bool> MarkDeliveredAsync(Guid id, string adminId);
    Task<IReadOnlyList<ItemDto>> GetAllForAdminAsync();
}
