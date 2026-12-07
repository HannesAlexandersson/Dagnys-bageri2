using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class ContactPersonConfiguration : IEntityTypeConfiguration<ContactPerson>
{
    public void Configure(EntityTypeBuilder<ContactPerson> builder)
    {
        builder.ToTable("contactpersons");

        builder.Property(cp => cp.Id)
            .HasColumnName("id");

        builder.Property(cp => cp.Name)
            .HasColumnName("name")
            .HasMaxLength(150)
            .IsUnicode(false)
            .IsRequired();
    }
}
