using CampusLostAndFound.Domain.Enums;

namespace CampusLostAndFound.Domain.Entities;

public class ItemPost
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ItemType ItemType { get; set; }
    public ItemStatus Status { get; set; } = ItemStatus.Open;

    public Guid? CategoryId { get; set; }
    public Category? Category { get; set; }

    public string OwnerId { get; set; } = string.Empty;
    public AppUser? Owner { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsArchived { get; set; }

    public ICollection<ItemImage> Images { get; set; } = new List<ItemImage>();
    public ICollection<ClaimRequest> Claims { get; set; } = new List<ClaimRequest>();
    public ICollection<ItemStatusHistory> StatusHistory { get; set; } = new List<ItemStatusHistory>();
    public ArchivedItemRecord? ArchivedRecord { get; set; }
}
