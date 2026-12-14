using CampusLostAndFound.Application.Interfaces.Repositories;
using CampusLostAndFound.Domain.Entities;
using CampusLostAndFound.Domain.Enums;
using CampusLostAndFound.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CampusLostAndFound.Infrastructure.Repositories;

public class ClaimRepository : IClaimRepository
{
    private readonly LostAndFoundDbContext _dbContext;

    public ClaimRepository(LostAndFoundDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<ClaimRequest?> GetByIdAsync(Guid id)
    {
        return await _dbContext.ClaimRequests
            .Include(c => c.ItemPost)
            .Include(c => c.Notes)
            .Include(c => c.HandoverRecord)
                .ThenInclude(h => h!.Proofs)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<ClaimRequest?> GetByIdNoTrackingAsync(Guid id)
    {
        return await _dbContext.ClaimRequests
            .AsNoTracking()
            .Include(c => c.ItemPost)
            .Include(c => c.Notes)
            .Include(c => c.HandoverRecord)
                .ThenInclude(h => h!.Proofs)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IReadOnlyList<ClaimRequest>> GetPendingAsync()
    {
        return await _dbContext.ClaimRequests
            .AsNoTracking()
            .Include(c => c.ItemPost)
            .Where(c => c.Status == ClaimStatus.Pending || c.Status == ClaimStatus.UnderReview)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<ClaimRequest>> GetAllAsync()
    {
        return await _dbContext.ClaimRequests
            .AsNoTracking()
            .Include(c => c.ItemPost)
            .Include(c => c.Notes)
            .Include(c => c.HandoverRecord)
                .ThenInclude(h => h!.Proofs)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task<IReadOnlyList<HandoverRecord>> GetDeliveryRecordsAsync()
    {
        return await _dbContext.HandoverRecords
            .AsNoTracking()
            .Include(h => h.ItemPost)
            .Include(h => h.Proofs)
            .OrderByDescending(h => h.HandedOverAt)
            .ToListAsync();
    }

    public Task<bool> HasActiveClaimAsync(Guid itemPostId, string requesterId)
    {
        return _dbContext.ClaimRequests.AnyAsync(c =>
            c.ItemPostId == itemPostId &&
            c.RequesterId == requesterId &&
            (c.Status == ClaimStatus.Pending ||
             c.Status == ClaimStatus.UnderReview ||
             c.Status == ClaimStatus.Approved ||
             c.Status == ClaimStatus.HandedOver));
    }

    public async Task AddAsync(ClaimRequest claim)
    {
        await _dbContext.ClaimRequests.AddAsync(claim);
    }

    public Task UpdateAsync(ClaimRequest claim)
    {
        // The entity is loaded by this DbContext and is already tracked.
        return Task.CompletedTask;
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }

    public async Task RejectClaimAsync(Guid claimId, string reviewerId, DateTime reviewedAt, string? note)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync();

        var claim = await _dbContext.ClaimRequests
            .Include(c => c.Notes)
            .FirstOrDefaultAsync(c => c.Id == claimId);

        if (claim == null)
            throw new KeyNotFoundException("The claim could not be found.");

        if (claim.Status != ClaimStatus.Pending && claim.Status != ClaimStatus.UnderReview)
            throw new InvalidOperationException("Only pending or under-review claims can be rejected.");

        claim.Status = ClaimStatus.Rejected;
        claim.ReviewedAt = reviewedAt;
        claim.ReviewedById = reviewerId;

        if (!string.IsNullOrWhiteSpace(note))
        {
            claim.Notes.Add(new ClaimNote
            {
                ClaimRequestId = claim.Id,
                Note = note.Trim(),
                CreatedAt = reviewedAt,
                CreatedById = reviewerId
            });
        }

        await _dbContext.SaveChangesAsync();
        await transaction.CommitAsync();
    }

    public async Task CompleteHandoverAsync(
        Guid claimId,
        string reviewerId,
        DateTime reviewedAt,
        HandoverRecord handoverRecord,
        HandoverProof handoverProof,
        ItemStatusHistory statusHistory)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync();

        var claim = await _dbContext.ClaimRequests
            .Include(c => c.ItemPost)
                .ThenInclude(i => i!.StatusHistory)
            .Include(c => c.ItemPost)
                .ThenInclude(i => i!.ArchivedRecord)
            .Include(c => c.HandoverRecord)
            .FirstOrDefaultAsync(c => c.Id == claimId);

        if (claim == null)
            throw new KeyNotFoundException("The claim could not be found.");

        if (claim.Status != ClaimStatus.Pending &&
            claim.Status != ClaimStatus.UnderReview &&
            claim.Status != ClaimStatus.Approved)
        {
            throw new InvalidOperationException("This claim is no longer eligible for handover.");
        }

        if (claim.HandoverRecord != null)
            throw new InvalidOperationException("A handover record already exists for this claim.");

        var item = claim.ItemPost;
        if (item == null)
            throw new InvalidOperationException("The item associated with this claim could not be found.");

        if (item.Status == ItemStatus.Delivered || item.Status == ItemStatus.Archived)
            throw new InvalidOperationException("This item has already been delivered or archived.");

        var previousStatus = item.Status;

        claim.Status = ClaimStatus.HandedOver;
        claim.ReviewedAt = reviewedAt;
        claim.ReviewedById = reviewerId;

        item.Status = ItemStatus.Delivered;
        item.IsArchived = true;
        item.ArchivedRecord ??= new ArchivedItemRecord
        {
            ItemPostId = item.Id,
            ArchivedById = reviewerId,
            ArchivedAt = reviewedAt,
            Reason = "Item handed over after claim verification."
        };

        statusHistory.FromStatus = previousStatus;
        statusHistory.ToStatus = ItemStatus.Delivered;
        statusHistory.ItemPostId = item.Id;
        statusHistory.ChangedById = reviewerId;
        statusHistory.ChangedAt = reviewedAt;
        item.StatusHistory.Add(statusHistory);

        handoverRecord.ClaimRequestId = claim.Id;
        handoverRecord.ItemPostId = item.Id;
        handoverRecord.HandedOverById = reviewerId;
        handoverRecord.HandedOverAt = reviewedAt;
        handoverRecord.ClaimRequest = claim;
        handoverRecord.ItemPost = item;
        handoverProof.HandoverRecordId = handoverRecord.Id;
        handoverProof.HandoverRecord = handoverRecord;
        handoverRecord.Proofs.Add(handoverProof);

        _dbContext.HandoverRecords.Add(handoverRecord);

        await _dbContext.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
