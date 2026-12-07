using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class InventoryConfiguration : IEntityTypeConfiguration<Inventory>
{
    public void Configure(EntityTypeBuilder<Inventory> builder)
    {
        builder.ToTable("inventories");

        builder.Property(i => i.Id)
            .HasColumnName("id");

        builder.Property(i => i.SupplyId)
            .HasColumnName("supply_id")
            .IsRequired();

        builder.Property(i => i.QuantityInStock)
            .HasColumnName("quantity_in_stock")
            .IsRequired();

        builder.HasOne(i => i.Supply)
            .WithOne(s => s.Inventory)
            .HasForeignKey<Inventory>(i => i.SupplyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
