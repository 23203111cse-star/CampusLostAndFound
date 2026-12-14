using CampusLostAndFound.Domain.Entities;

namespace CampusLostAndFound.Application.Interfaces.Repositories;

public interface IClaimRepository
{
    Task<ClaimRequest?> GetByIdAsync(Guid id);
    Task<ClaimRequest?> GetByIdNoTrackingAsync(Guid id);
    Task<IReadOnlyList<ClaimRequest>> GetPendingAsync();
    Task<IReadOnlyList<ClaimRequest>> GetAllAsync();
    Task<IReadOnlyList<HandoverRecord>> GetDeliveryRecordsAsync();
    Task<bool> HasActiveClaimAsync(Guid itemPostId, string requesterId);
    Task AddAsync(ClaimRequest claim);
    Task UpdateAsync(ClaimRequest claim);
    Task SaveChangesAsync();

    Task CompleteHandoverAsync(
        Guid claimId,
        string reviewerId,
        DateTime reviewedAt,
        HandoverRecord handoverRecord,
        HandoverProof handoverProof,
        ItemStatusHistory statusHistory);

    Task RejectClaimAsync(Guid claimId, string reviewerId, DateTime reviewedAt, string? note);
}
