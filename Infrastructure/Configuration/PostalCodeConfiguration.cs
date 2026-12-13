using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class PostalCodeConfiguration : IEntityTypeConfiguration<PostalCode>
{
    public void Configure(EntityTypeBuilder<PostalCode> builder)
    {
        builder.ToTable("postalcodes");

        builder.Property(p => p.Id)
            .HasColumnName("id");

        builder.Property(p => p.Code)
            .HasColumnName("postalcode")
            .HasMaxLength(5)
            .IsRequired()
            .IsUnicode(false);

        builder.Property(p => p.CityId)
            .HasColumnName("city_id")
            .IsRequired();

        builder.HasIndex(p => p.Code).IsUnique();

        builder.HasMany(p => p.Addresses)
            .WithOne(a => a.PostalCode)
            .HasForeignKey(a => a.PostalCodeId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}