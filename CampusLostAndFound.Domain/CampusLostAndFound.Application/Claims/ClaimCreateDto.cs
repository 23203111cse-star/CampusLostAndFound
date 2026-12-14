namespace CampusLostAndFound.Application.Claims;

public class ClaimCreateDto
{
    public Guid ItemPostId { get; set; }
    public string? Message { get; set; }
    public string? ContactInfo { get; set; }
}
