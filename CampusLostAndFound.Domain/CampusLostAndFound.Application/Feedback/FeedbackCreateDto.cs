namespace CampusLostAndFound.Application.Feedback;

public class FeedbackCreateDto
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public int? Rating { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
}
