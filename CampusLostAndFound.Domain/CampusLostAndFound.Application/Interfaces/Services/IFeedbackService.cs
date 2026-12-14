using CampusLostAndFound.Application.Feedback;

namespace CampusLostAndFound.Application.Interfaces.Services;

public interface IFeedbackService
{
    Task<FeedbackDto> CreateAsync(FeedbackCreateDto dto, string? userId);
    Task<IReadOnlyList<FeedbackDto>> GetAllAsync();
    Task<bool> MarkReviewedAsync(Guid id, string reviewerId);
    Task<bool> ReplyAsync(Guid id, string reviewerId, string reply);
    Task<bool> DeleteAsync(Guid id, string deletedById);
}
