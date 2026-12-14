using CampusLostAndFound.Domain.Enums;

namespace CampusLostAndFound.Application.Claims;

public class ClaimRequestDto
{
    public Guid Id { get; set; }
    public Guid ItemPostId { get; set; }
    public string? ItemTitle { get; set; }
    public string RequesterId { get; set; } = string.Empty;
    public string? RequesterEmail { get; set; }
    public string? RequesterName { get; set; }
    public ClaimStatus Status { get; set; }
    public string? Message { get; set; }
    public string? ContactInfo { get; set; }
    public string? AdminNote { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewedById { get; set; }
    public string? ReviewedByName { get; set; }
}
