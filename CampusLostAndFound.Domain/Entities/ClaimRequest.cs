using CampusLostAndFound.Domain.Enums;

namespace CampusLostAndFound.Domain.Entities;

public class ClaimRequest
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ItemPostId { get; set; }
    public ItemPost? ItemPost { get; set; }

    public string RequesterId { get; set; } = string.Empty;
    public AppUser? Requester { get; set; }

    public ClaimStatus Status { get; set; } = ClaimStatus.Pending;
    public string? Message { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewedById { get; set; }
    public AppUser? ReviewedBy { get; set; }

    public string? ContactInfo { get; set; }

    public ICollection<ClaimNote> Notes { get; set; } = new List<ClaimNote>();
    public HandoverRecord? HandoverRecord { get; set; }
}
