using CampusLostAndFound.Application.Claims;
using CampusLostAndFound.Domain.Enums;

namespace CampusLostAndFound.Application.Interfaces.Services;

public interface IClaimService
{
    Task<ClaimRequestDto> CreateClaimAsync(ClaimCreateDto dto, string requesterId);
    Task<ClaimRequestDto?> ReviewAsync(ClaimReviewDto dto, string reviewerId);
    Task<ClaimRequestDto?> ApproveAsync(Guid claimId, string reviewerId, ProofType proofType, string proofData);
    Task<ClaimRequestDto?> RejectAsync(Guid claimId, string reviewerId, string? note);
    Task<ClaimRequestDto?> MarkDeliveredAsync(Guid claimId, string reviewerId, string? deliveryNote);
    Task<ClaimRequestDto?> GetByIdAsync(Guid id);
    Task<IReadOnlyList<ClaimRequestDto>> GetPendingAsync();
    Task<IReadOnlyList<ClaimRequestDto>> GetAllAsync();
    Task<IReadOnlyList<DeliveryRecordDto>> GetDeliveryRecordsAsync();
}
