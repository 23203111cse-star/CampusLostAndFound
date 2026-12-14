namespace CampusLostAndFound.Domain.Entities;

public class ClaimNote
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClaimRequestId { get; set; }
    public ClaimRequest? ClaimRequest { get; set; }

    public string Note { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string CreatedById { get; set; } = string.Empty;
}
