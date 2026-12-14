namespace CampusLostAndFound.Domain.Entities;

public class HandoverRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ItemPostId { get; set; }
    public ItemPost? ItemPost { get; set; }
    public Guid ClaimRequestId { get; set; }
    public ClaimRequest? ClaimRequest { get; set; }

    public DateTime HandedOverAt { get; set; } = DateTime.UtcNow;
    public string HandedOverById { get; set; } = string.Empty;

    // Receiver (claimant) info
    public string? ReceivedByName { get; set; }
    public string? ReceivedByContact { get; set; }

    // Finder (person who posted the found item) info
    public string? FoundByName { get; set; }
    public string? FoundByContact { get; set; }

    public string? DeliveryNote { get; set; }

    public ICollection<HandoverProof> Proofs { get; set; } = new List<HandoverProof>();
}
