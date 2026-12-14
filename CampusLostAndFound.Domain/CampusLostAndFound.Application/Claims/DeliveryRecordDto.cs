namespace CampusLostAndFound.Application.Claims;

public class DeliveryRecordDto
{
    public Guid Id { get; set; }
    public Guid ItemPostId { get; set; }
    public string? ItemTitle { get; set; }
    public Guid ClaimRequestId { get; set; }
    public DateTime HandedOverAt { get; set; }
    public string? HandedOverByName { get; set; }

    // Receiver = person who claimed (e.g. Rana)
    public string? ReceivedByName { get; set; }
    public string? ReceivedByContact { get; set; }

    // Finder = person who posted the found item (e.g. Person B)
    public string? FoundByName { get; set; }
    public string? FoundByContact { get; set; }

    public string? DeliveryNote { get; set; }
    public string? ProofType { get; set; }
    public string? ProofData { get; set; }
}
