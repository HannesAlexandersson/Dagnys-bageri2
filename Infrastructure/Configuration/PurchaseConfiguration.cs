using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class PurchaseConfiguration : IEntityTypeConfiguration<Purchase>
{
    public void Configure(EntityTypeBuilder<Purchase> builder)
    {
        builder.ToTable("purchases");

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.SupplyId)
            .HasColumnName("supply_id")
            .IsRequired();

        builder.Property(p => p.OrderId)
            .HasColumnName("order_id")
            .IsRequired();

        builder.Property(p => p.Quantity)
            .HasColumnName("quantity")
            .IsRequired();

        builder.Property(p => p.PurchasePrice)
            .HasColumnName("purchaseprice")
            .HasPrecision(12, 2)
            .IsRequired();

        builder.HasOne(p => p.Supply)
            .WithMany(s => s.Purchases)
            .HasForeignKey(p => p.SupplyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Order)
            .WithMany(o => o.Purchases)
            .HasForeignKey(p => p.OrderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
