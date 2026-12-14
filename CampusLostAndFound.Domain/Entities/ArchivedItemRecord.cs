namespace CampusLostAndFound.Domain.Entities;

public class ArchivedItemRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ItemPostId { get; set; }
    public ItemPost? ItemPost { get; set; }

    public DateTime ArchivedAt { get; set; } = DateTime.UtcNow;
    public string ArchivedById { get; set; } = string.Empty;
    public string? Reason { get; set; }
}
