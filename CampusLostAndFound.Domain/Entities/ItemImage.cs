namespace CampusLostAndFound.Domain.Entities;

public class ItemImage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ItemPostId { get; set; }
    public ItemPost? ItemPost { get; set; }
    public string Url { get; set; } = string.Empty;
    public string? Caption { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
