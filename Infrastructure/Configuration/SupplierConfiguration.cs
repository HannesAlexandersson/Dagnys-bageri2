using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("suppliers");

        builder.Property(s => s.Id)
            .HasColumnName("id");

        builder.Property(s => s.Name)
            .HasColumnName("name")
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(s => s.Name)
            .IsUnique();

        builder.Property(s => s.ContactPersonId)
            .HasColumnName("contactperson_id");

        builder.Property(s => s.Phone)
            .HasColumnName("phone")
            .HasMaxLength(15)
            .IsRequired();

        builder.HasIndex(s => s.Phone)
            .IsUnique();

        builder.Property(s => s.Email)
            .HasColumnName("email")
            .HasMaxLength(128)
            .IsRequired();

        builder.HasIndex(s => s.Email)
            .IsUnique();

        builder.Property(s => s.AddressId)
            .HasColumnName("address_id")
            .IsRequired();

        // a Supplier have only one Address in this application since Dagny never ever ships or visits the suppliers
        builder.HasOne(s => s.Address)
            .WithOne(a => a.Supplier)
            .HasForeignKey<Supplier>(s => s.AddressId)
            .OnDelete(DeleteBehavior.SetNull);

        // a one to one relationship. A contectperson can only work on one company, so even of 2 contactpersons have the same name it still 2 seperate rows in the table
        builder.HasOne(s => s.ContactPerson)
     .WithOne(cp => cp.Supplier)
     .HasForeignKey<Supplier>(s => s.ContactPersonId)
     .OnDelete(DeleteBehavior.SetNull);

    }
}
