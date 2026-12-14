using CampusLostAndFound.Domain.Entities;
using CampusLostAndFound.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CampusLostAndFound.Infrastructure.Data;

public class LostAndFoundDbContext : IdentityDbContext<ApplicationUser>
{
    public LostAndFoundDbContext(DbContextOptions<LostAndFoundDbContext> options)
        : base(options)
    {
    }

    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<ItemPost> ItemPosts => Set<ItemPost>();
    public DbSet<ItemImage> ItemImages => Set<ItemImage>();
    public DbSet<ClaimRequest> ClaimRequests => Set<ClaimRequest>();
    public DbSet<ClaimNote> ClaimNotes => Set<ClaimNote>();
    public DbSet<HandoverRecord> HandoverRecords => Set<HandoverRecord>();
    public DbSet<HandoverProof> HandoverProofs => Set<HandoverProof>();
    public DbSet<ItemStatusHistory> ItemStatusHistories => Set<ItemStatusHistory>();
    public DbSet<ArchivedItemRecord> ArchivedItemRecords => Set<ArchivedItemRecord>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<FeedbackEntry> FeedbackEntries => Set<FeedbackEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("AppUsers");
            entity.HasKey(u => u.Id);
            entity.Property(u => u.DisplayName).HasMaxLength(120).IsRequired();
            entity.Property(u => u.Role).HasMaxLength(30).IsRequired();
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.Property(c => c.Name).HasMaxLength(80).IsRequired();
        });

        modelBuilder.Entity<ItemPost>(entity =>
        {
            entity.Property(i => i.Title).HasMaxLength(120).IsRequired();
            entity.HasOne(i => i.Category)
                .WithMany(c => c.Items)
                .HasForeignKey(i => i.CategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(i => i.Owner)
                .WithMany(u => u.OwnedItems)
                .HasForeignKey(i => i.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasMany(i => i.Images)
                .WithOne(img => img.ItemPost)
                .HasForeignKey(img => img.ItemPostId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(i => i.Claims)
                .WithOne(c => c.ItemPost)
                .HasForeignKey(c => c.ItemPostId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(i => i.ArchivedRecord)
                .WithOne(a => a.ItemPost)
                .HasForeignKey<ArchivedItemRecord>(a => a.ItemPostId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ClaimRequest>(entity =>
        {
            entity.Property(c => c.ContactInfo).HasMaxLength(500);
            entity.HasOne(c => c.Requester)
                .WithMany(u => u.Claims)
                .HasForeignKey(c => c.RequesterId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.ReviewedBy)
                .WithMany()
                .HasForeignKey(c => c.ReviewedById)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ClaimNote>(entity =>
        {
            entity.Property(n => n.Note).HasMaxLength(2000);
        });

        modelBuilder.Entity<HandoverRecord>(entity =>
        {
            entity.Property(h => h.ReceivedByName).HasMaxLength(200);
            entity.Property(h => h.ReceivedByContact).HasMaxLength(200);
            entity.Property(h => h.FoundByName).HasMaxLength(200);
            entity.Property(h => h.FoundByContact).HasMaxLength(200);
            entity.Property(h => h.DeliveryNote).HasMaxLength(2000);
            entity.HasMany(h => h.Proofs)
                .WithOne(p => p.HandoverRecord)
                .HasForeignKey(p => p.HandoverRecordId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ItemStatusHistory>(entity =>
        {
            entity.Property(h => h.Note).HasMaxLength(2000);
        });

        modelBuilder.Entity<AuditLog>(entity =>
        {
            entity.Property(a => a.Action).HasMaxLength(120).IsRequired();
        });

        modelBuilder.Entity<FeedbackEntry>(entity =>
        {
            entity.Property(f => f.UserId).HasMaxLength(120);
            entity.Property(f => f.Name).HasMaxLength(120);
            entity.Property(f => f.Email).HasMaxLength(200);
            entity.Property(f => f.Subject).HasMaxLength(160).IsRequired();
            entity.Property(f => f.Message).HasMaxLength(4000).IsRequired();
            entity.Property(f => f.AdminReply).HasMaxLength(2000);
            entity.Property(f => f.ReviewedById).HasMaxLength(120);
        });
    }
}
