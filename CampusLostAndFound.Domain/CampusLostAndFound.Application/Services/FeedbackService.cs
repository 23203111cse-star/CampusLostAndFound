using CampusLostAndFound.Application.Feedback;
using CampusLostAndFound.Application.Interfaces.Repositories;
using CampusLostAndFound.Application.Interfaces.Services;
using CampusLostAndFound.Domain.Entities;

namespace CampusLostAndFound.Application.Services;

public class FeedbackService : IFeedbackService
{
    private readonly IFeedbackRepository _feedbackRepository;
    private readonly IAuditService _auditService;

    public FeedbackService(IFeedbackRepository feedbackRepository, IAuditService auditService)
    {
        _feedbackRepository = feedbackRepository;
        _auditService = auditService;
    }

    public async Task<FeedbackDto> CreateAsync(FeedbackCreateDto dto, string? userId)
    {
        var rating = dto.Rating is >= 1 and <= 5 ? dto.Rating : null;

        var entry = new FeedbackEntry
        {
            UserId = string.IsNullOrWhiteSpace(userId) ? null : userId,
            Name = string.IsNullOrWhiteSpace(dto.Name) ? null : dto.Name.Trim(),
            Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim(),
            Rating = rating,
            Subject = (dto.Subject ?? string.Empty).Trim(),
            Message = (dto.Message ?? string.Empty).Trim(),
            CreatedAt = DateTime.UtcNow,
            IsReviewed = false
        };

        await _feedbackRepository.AddAsync(entry);
        await _feedbackRepository.SaveChangesAsync();

        await _auditService.LogAsync("CreateFeedback", nameof(FeedbackEntry), entry.Id.ToString(), userId ?? "Anonymous", entry.Subject);

        return Map(entry);
    }

    public async Task<IReadOnlyList<FeedbackDto>> GetAllAsync()
    {
        var all = await _feedbackRepository.GetAllAsync();
        return all.Select(Map).ToList();
    }

    public async Task<bool> MarkReviewedAsync(Guid id, string reviewerId)
    {
        var entry = await _feedbackRepository.GetByIdAsync(id);
        if (entry == null) return false;

        entry.IsReviewed = true;
        entry.ReviewedAt = DateTime.UtcNow;
        entry.ReviewedById = reviewerId;

        await _feedbackRepository.SaveChangesAsync();
        await _auditService.LogAsync("ReviewFeedback", nameof(FeedbackEntry), id.ToString(), reviewerId, entry.Subject);
        return true;
    }

    public async Task<bool> ReplyAsync(Guid id, string reviewerId, string reply)
    {
        var entry = await _feedbackRepository.GetByIdAsync(id);
        if (entry == null) return false;

        entry.AdminReply = string.IsNullOrWhiteSpace(reply) ? null : reply.Trim();
        entry.IsReviewed = true;
        entry.ReviewedAt = DateTime.UtcNow;
        entry.ReviewedById = reviewerId;

        await _feedbackRepository.SaveChangesAsync();
        await _auditService.LogAsync("ReplyFeedback", nameof(FeedbackEntry), id.ToString(), reviewerId, entry.AdminReply);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, string deletedById)
    {
        var entry = await _feedbackRepository.GetByIdAsync(id);
        if (entry == null) return false;

        _feedbackRepository.Remove(entry);
        await _feedbackRepository.SaveChangesAsync();
        await _auditService.LogAsync("DeleteFeedback", nameof(FeedbackEntry), id.ToString(), deletedById, entry.Subject);
        return true;
    }

    private static FeedbackDto Map(FeedbackEntry e) => new()
    {
        Id = e.Id,
        UserId = e.UserId,
        Name = e.Name,
        Email = e.Email,
        Rating = e.Rating,
        Subject = e.Subject,
        Message = e.Message,
        CreatedAt = e.CreatedAt,
        IsReviewed = e.IsReviewed,
        ReviewedAt = e.ReviewedAt,
        ReviewedById = e.ReviewedById,
        AdminReply = e.AdminReply
    };
}
