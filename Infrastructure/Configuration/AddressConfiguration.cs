using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> builder)
    {
        builder.ToTable("Addresses");

        builder.Property(a => a.Id).HasColumnName("id");

        builder.Property(a => a.AddressLine)
        .HasColumnName("address_line")
        .HasMaxLength(60)
        .IsUnicode(false)
        .IsRequired();

        builder.Property(a => a.AddressTypeId)
        .HasColumnName("addresstype_id")
        .IsRequired();

        builder.Property(a => a.PostalCodeId).HasColumnName("postalcode_id").IsRequired();

        builder.HasOne(at => at.AddressType)
           .WithMany(a => a.Addresses)
           .HasForeignKey(at => at.AddressTypeId)
           .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Supplier)
            .WithOne(s => s.Address)
            .HasForeignKey<Supplier>(s => s.AddressId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
