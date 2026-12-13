using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.ToTable("cities");

        builder.Property(c => c.Id)
            .HasColumnName("id");

        builder.Property(c => c.Name)
       .HasColumnName("city")
       .HasMaxLength(50)
        .IsUnicode(false)
       .IsRequired();

        builder.HasMany(c => c.PostalCodes)
     .WithOne(p => p.City)
     .HasForeignKey(p => p.CityId)
     .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(c => c.Name).IsUnique();


    }
}
