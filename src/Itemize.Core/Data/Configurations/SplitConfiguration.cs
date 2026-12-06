using Itemize.Core.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Itemize.Core.Data.Configurations;

internal sealed class SplitConfiguration : IEntityTypeConfiguration<Split>
{
    public void Configure(EntityTypeBuilder<Split> split)
    {
        split.Property(s => s.Id).HasDefaultValueSql("uuidv7()");
        split.Property(s => s.CreatedAt).HasDefaultValueSql("now()");
        split.Property(s => s.UpdatedAt).HasDefaultValueSql("now()");

        split.HasMany(s => s.Participants)
            .WithOne(p => p.Split)
            .HasForeignKey(p => p.SplitId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class SplitParticipantConfiguration : IEntityTypeConfiguration<SplitParticipant>
{
    public void Configure(EntityTypeBuilder<SplitParticipant> participant)
    {
        participant.Property(p => p.Id).HasDefaultValueSql("uuidv7()");

        // Loading a split's participants.
        participant.HasIndex(p => p.SplitId);

        // At most one payer per split. Named, so it is a second index rather than a change to the one above.
        participant.HasIndex(p => p.SplitId, "one_payer_per_split")
            .IsUnique()
            .HasFilter("is_payer")
            .HasDatabaseName("ix_split_participants_one_payer_per_split");
    }
}

internal sealed class SplitItemShareConfiguration : IEntityTypeConfiguration<SplitItemShare>
{
    public void Configure(EntityTypeBuilder<SplitItemShare> share)
    {
        share.HasKey(s => new { s.LineItemId, s.ParticipantId });

        share.HasOne(s => s.LineItem)
            .WithMany(li => li.Shares)
            .HasForeignKey(s => s.LineItemId)
            .OnDelete(DeleteBehavior.Cascade);

        share.HasOne(s => s.Participant)
            .WithMany(p => p.Shares)
            .HasForeignKey(s => s.ParticipantId)
            .OnDelete(DeleteBehavior.Cascade);

        share.ToTable(t => t.HasCheckConstraint("ck_split_item_shares_shares_positive", "shares > 0"));
    }
}
