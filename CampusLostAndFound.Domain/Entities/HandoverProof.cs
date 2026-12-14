using CampusLostAndFound.Domain.Enums;

namespace CampusLostAndFound.Domain.Entities;

public class HandoverProof
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid HandoverRecordId { get; set; }
    public HandoverRecord? HandoverRecord { get; set; }

    public ProofType ProofType { get; set; }
    public string ProofData { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
