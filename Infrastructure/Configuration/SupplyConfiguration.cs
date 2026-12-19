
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

        // SupplierId should be nullable so we can delete the supplier without any issues on the suppllies
        builder.Property(s => s.SupplierId)
            .HasColumnName("supplier_id")
            .IsRequired(false);

        // the relastionship is that a supplier can have many supplies but a supply can only have one supplier. i know you ptobably see it differently, that you can buy milk from Ica AND from COOP, but I see it as a list of supplies you already HAVE bought and thus a supplie can only have been bought once from ONE place at a time. If dagny buys milk 2 times from 2 different suppliers then there will be 2 entrys of milk in the table with different prices and different suppliers. this seems much more logical to me. 
        builder.HasOne(s => s.Supplier)
            .WithMany(s => s.Supplies)
            .HasForeignKey(s => s.SupplierId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull); //when we delete a supplier the supplier column should show NULL.
    }
}
