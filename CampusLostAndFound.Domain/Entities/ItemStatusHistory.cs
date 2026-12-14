using CampusLostAndFound.Domain.Enums;

namespace CampusLostAndFound.Domain.Entities;

public class ItemStatusHistory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ItemPostId { get; set; }
    public ItemPost? ItemPost { get; set; }

    public ItemStatus FromStatus { get; set; }
    public ItemStatus ToStatus { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    public string ChangedById { get; set; } = string.Empty;
    public string? Note { get; set; }
}
