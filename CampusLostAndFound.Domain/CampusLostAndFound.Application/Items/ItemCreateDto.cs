using CampusLostAndFound.Domain.Enums;

namespace CampusLostAndFound.Application.Items;

public class ItemCreateDto
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public ItemType ItemType { get; set; }
    public Guid? CategoryId { get; set; }
    public List<string> ImageUrls { get; set; } = new();
}
