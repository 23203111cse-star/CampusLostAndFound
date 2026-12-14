namespace CampusLostAndFound.Domain.Entities;

public class FeedbackEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // Optional: if the user is signed in
    public string? UserId { get; set; }

    // Optional contact details (useful for anonymous feedback)
    public string? Name { get; set; }
    public string? Email { get; set; }

    public int? Rating { get; set; } // 1..5
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool IsReviewed { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewedById { get; set; }

    public string? AdminReply { get; set; }
}
