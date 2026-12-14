namespace CampusLostAndFound.Domain.Entities;

public class AppUser
{
    public string Id { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<ItemPost> OwnedItems { get; set; } = new List<ItemPost>();
    public ICollection<ClaimRequest> Claims { get; set; } = new List<ClaimRequest>();
}
