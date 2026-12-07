using Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configuration;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");

        builder.Property(o => o.Id)
            .HasColumnName("id");

        builder.Property(o => o.OrderDate)
            .HasColumnName("orderdate")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(o => o.Orderprice)
            .HasColumnName("orderprice")
            .HasPrecision(12, 2)
            .IsRequired();
    }
}
