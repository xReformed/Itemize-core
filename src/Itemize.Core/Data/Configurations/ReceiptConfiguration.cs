using Itemize.Core.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Itemize.Core.Data.Configurations;

internal sealed class ReceiptConfiguration : IEntityTypeConfiguration<Receipt>
{
    public void Configure(EntityTypeBuilder<Receipt> receipt)
    {
        // Database defaults make hand-written SQL inserts easy; EF supplies its own values.
        receipt.Property(r => r.Id).HasDefaultValueSql("uuidv7()");
        receipt.Property(r => r.CreatedAt).HasDefaultValueSql("now()");
        receipt.Property(r => r.UpdatedAt).HasDefaultValueSql("now()");

        receipt.Property(r => r.Currency).HasMaxLength(3);
        receipt.Property(r => r.RawExtraction).HasColumnType("jsonb");
        receipt.PrimitiveCollection(r => r.ReviewIssues)
            .HasDefaultValueSql("'{}'")
            .ElementType().HasConversion<string>();

        receipt.HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        receipt.HasMany(r => r.LineItems)
            .WithOne(li => li.Receipt)
            .HasForeignKey(li => li.ReceiptId)
            .OnDelete(DeleteBehavior.Cascade);

        receipt.HasOne(r => r.Split)
            .WithOne(s => s.Receipt)
            .HasForeignKey<Split>(s => s.ReceiptId)
            .OnDelete(DeleteBehavior.Cascade);

        receipt.HasIndex(r => new { r.UserId, r.PurchaseDate }); // receipt list, newest first
        receipt.HasIndex(r => new { r.UserId, r.Status });       // "needs review" counts
        receipt.HasIndex(r => new { r.UserId, r.MerchantTin, r.InvoiceNumber }); // duplicate-scan check
    }
}

internal sealed class ReceiptLineItemConfiguration : IEntityTypeConfiguration<ReceiptLineItem>
{
    public void Configure(EntityTypeBuilder<ReceiptLineItem> lineItem)
    {
        lineItem.Property(li => li.Id).HasDefaultValueSql("uuidv7()");
        lineItem.Property(li => li.Quantity).HasPrecision(10, 3);

        lineItem.HasIndex(li => new { li.ReceiptId, li.Position });
    }
}
