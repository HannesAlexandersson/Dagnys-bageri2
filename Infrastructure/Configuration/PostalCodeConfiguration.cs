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

        builder.Property(c => c.CityId).HasColumnName("city_id");
        builder.Property(p => p.CityId)
    .HasColumnName("city_id")
    .IsRequired();

        builder.HasIndex(c => c.Code).IsUnique();

        builder
          .HasMany(c => c.Addresses)
          .WithOne(a => a.PostalCode)
          .HasForeignKey(f => f.PostalCodeId)
          .IsRequired()
          .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.City)
  .WithMany(c => c.PostalCodes)
  .HasForeignKey(p => p.CityId)
  .OnDelete(DeleteBehavior.Restrict);
    }
}
