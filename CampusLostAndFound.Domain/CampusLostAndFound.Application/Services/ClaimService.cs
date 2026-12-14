using CampusLostAndFound.Application.Claims;
using CampusLostAndFound.Application.Interfaces.Repositories;
using CampusLostAndFound.Application.Interfaces.Services;
using CampusLostAndFound.Domain.Entities;
using CampusLostAndFound.Domain.Enums;

namespace CampusLostAndFound.Application.Services;

public class ClaimService : IClaimService
{
    private readonly IClaimRepository _claimRepository;
    private readonly IItemRepository _itemRepository;
    private readonly IUserProfileRepository _userProfileRepository;
    private readonly IAuditService _auditService;

    public ClaimService(
        IClaimRepository claimRepository,
        IItemRepository itemRepository,
        IUserProfileRepository userProfileRepository,
        IAuditService auditService)
    {
        _claimRepository = claimRepository;
        _itemRepository = itemRepository;
        _userProfileRepository = userProfileRepository;
        _auditService = auditService;
    }

    public async Task<ClaimRequestDto> CreateClaimAsync(ClaimCreateDto dto, string requesterId)
    {
        if (string.IsNullOrWhiteSpace(requesterId))
            throw new UnauthorizedAccessException("You must be signed in to submit a claim.");

        await EnsureUserAsync(requesterId, "Student");

        var item = await _itemRepository.GetByIdAsync(dto.ItemPostId);
        if (item == null)
            throw new KeyNotFoundException("The item could not be found.");

        if (item.Status != ItemStatus.Open)
            throw new InvalidOperationException("Only open items can receive a new claim.");

        if (string.Equals(item.OwnerId, requesterId, StringComparison.Ordinal))
            throw new InvalidOperationException("You cannot submit a claim for your own item.");

        if (await _claimRepository.HasActiveClaimAsync(dto.ItemPostId, requesterId))
            throw new InvalidOperationException("You already have an active claim for this item.");

        var claim = new ClaimRequest
        {
            ItemPostId = dto.ItemPostId,
            RequesterId = requesterId,
            Message = dto.Message?.Trim(),
            ContactInfo = dto.ContactInfo?.Trim(),
            Status = ClaimStatus.Pending
        };

        await _claimRepository.AddAsync(claim);
        await _claimRepository.SaveChangesAsync();
        await _auditService.LogAsync("CreateClaim", nameof(ClaimRequest), claim.Id.ToString(), requesterId, dto.Message);
        return MapToDto(claim, item);
    }

    public async Task<ClaimRequestDto?> ReviewAsync(ClaimReviewDto dto, string reviewerId)
    {
        await EnsureUserAsync(reviewerId, "Staff");

        // Use tracked load so SaveChanges picks up the mutation
        var claim = await _claimRepository.GetByIdAsync(dto.ClaimRequestId);
        if (claim == null) return null;

        if (claim.Status != ClaimStatus.Pending && claim.Status != ClaimStatus.UnderReview)
            throw new InvalidOperationException("Only pending claims can be moved into review.");

        claim.Status = ClaimStatus.UnderReview;
        claim.ReviewedAt = DateTime.UtcNow;
        claim.ReviewedById = reviewerId;

        if (!string.IsNullOrWhiteSpace(dto.Note))
            claim.Notes.Add(new ClaimNote { Note = dto.Note, CreatedById = reviewerId });

        await _claimRepository.SaveChangesAsync();
        await _auditService.LogAsync("ReviewClaim", nameof(ClaimRequest), claim.Id.ToString(), reviewerId, dto.Note);
        var mapped = MapToDto(claim, null);
        mapped.AdminNote = string.IsNullOrWhiteSpace(dto.Note) ? mapped.AdminNote : dto.Note;
        return mapped;
    }

    public async Task<ClaimRequestDto?> ApproveAsync(Guid claimId, string reviewerId, ProofType proofType, string proofData)
    {
        await EnsureUserAsync(reviewerId, "Staff");

        if (!Enum.IsDefined(proofType))
            throw new InvalidOperationException("Please select a valid verification method.");

        var claimData = await _claimRepository.GetByIdNoTrackingAsync(claimId);
        if (claimData == null) return null;

        if (claimData.Status != ClaimStatus.Pending &&
            claimData.Status != ClaimStatus.UnderReview &&
            claimData.Status != ClaimStatus.Approved)
        {
            throw new InvalidOperationException("This claim is not eligible for approval or handover.");
        }

        var itemData = claimData.ItemPost;
        if (itemData == null)
            throw new InvalidOperationException("The item associated with this claim could not be found.");

        var safeProof = string.IsNullOrWhiteSpace(proofData)
            ? $"Verified by staff using {proofType}."
            : proofData.Trim();

        if (safeProof.Length > 2000)
            throw new InvalidOperationException("The proof note cannot exceed 2,000 characters.");

        var now = DateTime.UtcNow;

        var claimerName = (await _userProfileRepository.GetByIdAsync(claimData.RequesterId))?.DisplayName
                          ?? claimData.RequesterId;
        if (claimerName.Length == 36 && claimerName.Contains('-'))
            claimerName = await _userProfileRepository.GetEmailByIdentityIdAsync(claimData.RequesterId)
                          ?? claimerName;

        var finderName = (await _userProfileRepository.GetByIdAsync(itemData.OwnerId))?.DisplayName
                         ?? itemData.OwnerId;
        if (finderName.Length == 36 && finderName.Contains('-'))
            finderName = await _userProfileRepository.GetEmailByIdentityIdAsync(itemData.OwnerId)
                         ?? finderName;

        var handoverRecord = new HandoverRecord
        {
            Id = Guid.NewGuid(),
            ItemPostId = claimData.ItemPostId,
            ClaimRequestId = claimData.Id,
            HandedOverById = reviewerId,
            HandedOverAt = now,
            ReceivedByName = claimerName,
            ReceivedByContact = claimData.ContactInfo,
            FoundByName = finderName,
            DeliveryNote = $"Proof: {proofType} — {safeProof}"
        };

        var handoverProof = new HandoverProof
        {
            Id = Guid.NewGuid(),
            HandoverRecordId = handoverRecord.Id,
            ProofType = proofType,
            ProofData = safeProof,
            CreatedAt = now
        };

        var statusHistory = new ItemStatusHistory
        {
            Id = Guid.NewGuid(),
            ItemPostId = claimData.ItemPostId,
            FromStatus = itemData.Status,
            ToStatus = ItemStatus.Delivered,
            ChangedById = reviewerId,
            ChangedAt = now,
            Note = $"Claim approved and item handed over. Proof: {proofType} — {safeProof}"
        };

        await _claimRepository.CompleteHandoverAsync(
            claimId,
            reviewerId,
            now,
            handoverRecord,
            handoverProof,
            statusHistory);

        await _auditService.LogAsync(
            "ApproveClaim",
            nameof(ClaimRequest),
            claimId.ToString(),
            reviewerId,
            proofType.ToString());

        return new ClaimRequestDto
        {
            Id = claimData.Id,
            ItemPostId = claimData.ItemPostId,
            ItemTitle = itemData.Title,
            RequesterId = claimData.RequesterId,
            Status = ClaimStatus.HandedOver,
            Message = claimData.Message,
            ContactInfo = claimData.ContactInfo,
            CreatedAt = claimData.CreatedAt,
            ReviewedAt = now,
            ReviewedById = reviewerId
        };
    }

    public async Task<ClaimRequestDto?> RejectAsync(Guid claimId, string reviewerId, string? note)
    {
        await EnsureUserAsync(reviewerId, "Staff");

        var claimData = await _claimRepository.GetByIdNoTrackingAsync(claimId);
        if (claimData == null) return null;

        if (claimData.Status != ClaimStatus.Pending && claimData.Status != ClaimStatus.UnderReview)
            throw new InvalidOperationException("Only pending or under-review claims can be rejected.");

        if (note?.Length > 2000)
            throw new InvalidOperationException("The rejection note cannot exceed 2,000 characters.");

        var now = DateTime.UtcNow;
        await _claimRepository.RejectClaimAsync(claimId, reviewerId, now, note);

        await _auditService.LogAsync("RejectClaim", nameof(ClaimRequest), claimId.ToString(), reviewerId, note);

        return new ClaimRequestDto
        {
            Id = claimData.Id,
            ItemPostId = claimData.ItemPostId,
            ItemTitle = claimData.ItemPost?.Title,
            RequesterId = claimData.RequesterId,
            Status = Domain.Enums.ClaimStatus.Rejected,
            Message = claimData.Message,
            ContactInfo = claimData.ContactInfo,
            AdminNote = note,
            CreatedAt = claimData.CreatedAt,
            ReviewedAt = now,
            ReviewedById = reviewerId
        };
    }

    public async Task<ClaimRequestDto?> MarkDeliveredAsync(Guid claimId, string reviewerId, string? deliveryNote)
    {
        var claim = await _claimRepository.GetByIdNoTrackingAsync(claimId);
        if (claim == null) return null;

        if (claim.Status != ClaimStatus.Approved)
            throw new InvalidOperationException("A claim must be approved before it can be marked as delivered.");

        return await ApproveAsync(
            claimId,
            reviewerId,
            ProofType.Signature,
            string.IsNullOrWhiteSpace(deliveryNote) ? "Physical handover confirmed by staff." : deliveryNote);
    }

    public async Task<ClaimRequestDto?> GetByIdAsync(Guid id)
    {
        var claim = await _claimRepository.GetByIdNoTrackingAsync(id);
        if (claim == null) return null;
        var dto = MapToDto(claim, claim.ItemPost);
        dto.RequesterEmail = await _userProfileRepository.GetEmailByIdentityIdAsync(claim.RequesterId)
                             ?? claim.RequesterId;
        return dto;
    }

    public async Task<IReadOnlyList<ClaimRequestDto>> GetPendingAsync()
    {
        var claims = await _claimRepository.GetPendingAsync();
        var dtos = claims.Select(c => MapToDto(c, c.ItemPost)).ToList();
        await EnrichWithEmailsAsync(dtos);
        return dtos;
    }

    public async Task<IReadOnlyList<ClaimRequestDto>> GetAllAsync()
    {
        var claims = await _claimRepository.GetAllAsync();
        var dtos = claims.Select(c => MapToDto(c, c.ItemPost)).ToList();
        await EnrichWithEmailsAsync(dtos);
        return dtos;
    }

    public async Task<IReadOnlyList<DeliveryRecordDto>> GetDeliveryRecordsAsync()
    {
        var records = await _claimRepository.GetDeliveryRecordsAsync();
        var result = new List<DeliveryRecordDto>();

        foreach (var record in records)
        {
            var handedOverBy = await _userProfileRepository.GetByIdAsync(record.HandedOverById);
            var proof = record.Proofs.FirstOrDefault();

            result.Add(new DeliveryRecordDto
            {
                Id = record.Id,
                ItemPostId = record.ItemPostId,
                ItemTitle = record.ItemPost?.Title,
                ClaimRequestId = record.ClaimRequestId,
                HandedOverAt = record.HandedOverAt,
                HandedOverByName = handedOverBy?.DisplayName ?? record.HandedOverById,
                ReceivedByName = record.ReceivedByName,
                ReceivedByContact = record.ReceivedByContact,
                FoundByName = record.FoundByName,
                FoundByContact = record.FoundByContact,
                DeliveryNote = record.DeliveryNote,
                ProofType = proof?.ProofType.ToString(),
                ProofData = proof?.ProofData
            });
        }

        return result;
    }

    private static ClaimRequestDto MapToDto(ClaimRequest claim, ItemPost? item)
    {
        var latestNote = claim.Notes
            .OrderByDescending(n => n.CreatedAt)
            .FirstOrDefault();

        return new ClaimRequestDto
        {
            Id = claim.Id,
            ItemPostId = claim.ItemPostId,
            ItemTitle = item?.Title,
            RequesterId = claim.RequesterId,
            Status = claim.Status,
            Message = claim.Message,
            ContactInfo = claim.ContactInfo,
            AdminNote = latestNote?.Note,
            CreatedAt = claim.CreatedAt,
            ReviewedAt = claim.ReviewedAt,
            ReviewedById = claim.ReviewedById
        };
    }

    /// <summary>
    /// Looks up real emails for all requesters and sets RequesterEmail on each DTO.
    /// </summary>
    private async Task EnrichWithEmailsAsync(List<ClaimRequestDto> dtos)
    {
        foreach (var dto in dtos)
        {
            if (string.IsNullOrWhiteSpace(dto.RequesterEmail))
            {
                dto.RequesterEmail = await _userProfileRepository.GetEmailByIdentityIdAsync(dto.RequesterId)
                                     ?? dto.RequesterId;
            }
        }
    }

    private async Task EnsureUserAsync(string userId, string role)
    {
        if (string.IsNullOrWhiteSpace(userId)) return;
        if (await _userProfileRepository.GetByIdAsync(userId) != null) return;

        // Look up the real email from AspNetUsers to use as DisplayName
        var displayName = await _userProfileRepository.GetEmailByIdentityIdAsync(userId)
                          ?? userId;

        await _userProfileRepository.AddAsync(new AppUser
        {
            Id = userId,
            DisplayName = displayName,
            Role = role
        });
        await _userProfileRepository.SaveChangesAsync();
    }
}
