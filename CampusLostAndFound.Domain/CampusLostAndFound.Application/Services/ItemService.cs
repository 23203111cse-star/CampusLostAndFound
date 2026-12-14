using CampusLostAndFound.Application.Interfaces.Repositories;
using CampusLostAndFound.Application.Interfaces.Services;
using CampusLostAndFound.Application.Items;
using CampusLostAndFound.Domain.Entities;
using CampusLostAndFound.Domain.Enums;

namespace CampusLostAndFound.Application.Services;

public class ItemService : IItemService
{
    private readonly IItemRepository _itemRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUserProfileRepository _userProfileRepository;
    private readonly IAuditService _auditService;

    public ItemService(
        IItemRepository itemRepository,
        ICategoryRepository categoryRepository,
        IUserProfileRepository userProfileRepository,
        IAuditService auditService)
    {
        _itemRepository = itemRepository;
        _categoryRepository = categoryRepository;
        _userProfileRepository = userProfileRepository;
        _auditService = auditService;
    }

    public async Task<ItemDto> CreateAsync(ItemCreateDto dto, string ownerId)
    {
        await EnsureUserAsync(ownerId, "Student");

        var item = new ItemPost
        {
            Title = dto.Title,
            Description = dto.Description,
            ItemType = dto.ItemType,
            CategoryId = dto.CategoryId,
            OwnerId = ownerId,
            Status = ItemStatus.Open,
            Images = dto.ImageUrls.Select(url => new ItemImage { Url = url }).ToList()
        };

        item.StatusHistory.Add(new ItemStatusHistory
        {
            FromStatus = ItemStatus.Open,
            ToStatus = ItemStatus.Open,
            ChangedById = ownerId,
            Note = "Created"
        });

        await _itemRepository.AddAsync(item);
        await _itemRepository.SaveChangesAsync();
        await _auditService.LogAsync("CreateItem", nameof(ItemPost), item.Id.ToString(), ownerId, item.Title);
        return await MapToDtoAsync(item);
    }

    public async Task<ItemDto?> UpdateAsync(ItemUpdateDto dto, string ownerId, bool canManageAny = false)
    {
        await EnsureUserAsync(ownerId, "Student");

        var item = await _itemRepository.GetByIdAsync(dto.Id);
        if (item == null || (!canManageAny && item.OwnerId != ownerId))
            return null;

        item.Title = dto.Title;
        item.Description = dto.Description;
        item.CategoryId = dto.CategoryId;
        item.UpdatedAt = DateTime.UtcNow;

        // An empty upload means "keep the current images". Only replace the
        // collection when the user actually supplied one or more new images.
        if (dto.ImageUrls.Count > 0)
        {
            item.Images.Clear();
            foreach (var url in dto.ImageUrls)
                item.Images.Add(new ItemImage { Url = url });
        }

        // No UpdateAsync needed — entity is tracked, SaveChanges picks up changes
        await _itemRepository.SaveChangesAsync();
        await _auditService.LogAsync("UpdateItem", nameof(ItemPost), item.Id.ToString(), ownerId, item.Title);
        return await MapToDtoAsync(item);
    }

    public async Task<ItemDto?> GetByIdAsync(Guid id)
    {
        var item = await _itemRepository.GetByIdAsync(id);
        return item == null ? null : await MapToDtoAsync(item);
    }

    public async Task<IReadOnlyList<ItemDto>> SearchAsync(ItemSearchDto search)
    {
        var results = await _itemRepository.SearchAsync(
            search.Keyword,
            search.CategoryId,
            search.Status.HasValue ? (int)search.Status.Value : null,
            search.ItemType.HasValue ? (int)search.ItemType.Value : null);

        var list = new List<ItemDto>();
        foreach (var item in results)
            list.Add(await MapToDtoAsync(item));
        return list;
    }

    public async Task<bool> CloseAsync(Guid id, string closedById, string? reason, bool canManageAny = false)
    {
        await EnsureUserAsync(closedById, "Staff");

        var item = await _itemRepository.GetByIdAsync(id);
        if (item == null || (!canManageAny && item.OwnerId != closedById))
            return false;

        var previous = item.Status;
        item.Status = ItemStatus.Closed;
        item.IsArchived = true;
        item.ArchivedRecord = new ArchivedItemRecord
        {
            ItemPostId = item.Id,
            ArchivedById = closedById,
            Reason = reason
        };

        item.StatusHistory.Add(new ItemStatusHistory
        {
            FromStatus = previous,
            ToStatus = ItemStatus.Closed,
            ChangedById = closedById,
            Note = reason
        });

        await _itemRepository.SaveChangesAsync();
        await _auditService.LogAsync("CloseItem", nameof(ItemPost), item.Id.ToString(), closedById, reason);
        return true;
    }

    public async Task<bool> MarkDeliveredAsync(Guid id, string adminId)
    {
        var item = await _itemRepository.GetByIdAsync(id);
        if (item == null || item.Status != ItemStatus.Closed)
            return false;

        var previous = item.Status;
        item.Status = ItemStatus.Delivered;
        item.IsArchived = true;
        item.ArchivedRecord ??= new ArchivedItemRecord
        {
            ItemPostId = item.Id,
            ArchivedById = adminId,
            Reason = "Marked as delivered by staff."
        };

        item.StatusHistory.Add(new ItemStatusHistory
        {
            FromStatus = previous,
            ToStatus = ItemStatus.Delivered,
            ChangedById = adminId,
            Note = "Marked as delivered by staff."
        });

        await _itemRepository.SaveChangesAsync();
        await _auditService.LogAsync("MarkDelivered", nameof(ItemPost), item.Id.ToString(), adminId, null);
        return true;
    }

    public async Task<IReadOnlyList<ItemDto>> GetAllForAdminAsync()
    {
        var items = await _itemRepository.GetAllAsync();
        var list = new List<ItemDto>();
        foreach (var item in items)
            list.Add(await MapToDtoAsync(item));
        return list;
    }

    private async Task EnsureUserAsync(string userId, string role)
    {
        if (string.IsNullOrWhiteSpace(userId)) return;
        if (await _userProfileRepository.GetByIdAsync(userId) != null) return;

        await _userProfileRepository.AddAsync(new AppUser
        {
            Id = userId,
            DisplayName = userId,
            Role = role
        });
        await _userProfileRepository.SaveChangesAsync();
    }

    private async Task<ItemDto> MapToDtoAsync(ItemPost item)
    {
        string? categoryName = null;
        if (item.CategoryId.HasValue)
        {
            var category = await _categoryRepository.GetByIdAsync(item.CategoryId.Value);
            categoryName = category?.Name;
        }

        return new ItemDto
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            ItemType = item.ItemType,
            Status = item.Status,
            CategoryId = item.CategoryId,
            CategoryName = categoryName,
            OwnerId = item.OwnerId,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
            ImageUrls = item.Images.Select(i => i.Url).ToList()
        };
    }
}
