using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class SupplyConfiguration : IEntityTypeConfiguration<Supply>
{
    public void Configure(EntityTypeBuilder<Supply> builder)
    {
        builder.ToTable("supplies");

        builder.Property(s => s.Id)
            .HasColumnName("id");

        builder.Property(s => s.ArticleNumber)
            .HasColumnName("artickelnumber")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(s => s.ArticleNumber)
            .IsUnique();

        builder.Property(s => s.Name)
            .HasColumnName("name")
            .HasMaxLength(80)
            .IsRequired();

        builder.Property(s => s.PricePerKg)
            .HasColumnName("price_per_kg")
            .IsRequired();

        builder.Property(s => s.SupplierId)
            .HasColumnName("supplier_id")
            .IsRequired();

        builder.HasOne(s => s.Supplier)
            .WithMany(s => s.Supplies)
            .HasForeignKey(s => s.SupplierId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
