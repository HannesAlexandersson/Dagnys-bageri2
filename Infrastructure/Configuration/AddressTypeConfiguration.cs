using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class AddressTypeConfiguration : IEntityTypeConfiguration<AddressType>
{
    public void Configure(EntityTypeBuilder<AddressType> builder)
    {
        builder.ToTable("addresstypes");

        builder.Property(c => c.Id).HasColumnName("id");

        builder.Property(c => c.Type)
            .HasColumnName("addresstype")
            .HasMaxLength(60)
            .IsRequired()
            .IsUnicode(false);

        builder.HasIndex(a => a.Type)
            .IsUnique(); // my suppliers have only one address in dagnys records, since dagnys doesnt supply or ship anything ever to them, she only needs the one address
    }
}
