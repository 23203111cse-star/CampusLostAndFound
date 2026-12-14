using CampusLostAndFound.Domain.Enums;

namespace CampusLostAndFound.Application.Items;

public class ItemSearchDto
{
    public string? Keyword { get; set; }
    public Guid? CategoryId { get; set; }
    public ItemStatus? Status { get; set; }
    public ItemType? ItemType { get; set; }
}
