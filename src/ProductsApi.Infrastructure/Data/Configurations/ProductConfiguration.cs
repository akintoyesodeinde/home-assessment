using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductsApi.Domain.Entities;

namespace ProductsApi.Infrastructure.Data.Configurations;

/// <summary>
/// EF Core entity configuration for Product.
/// </summary>
public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(p => p.Description)
            .HasMaxLength(2000);

        builder.Property(p => p.Colour)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.Price)
            .IsRequired()
            .HasColumnType("decimal(18,2)");

        builder.Property(p => p.SKU)
            .IsRequired()
            .HasMaxLength(50);

        // Unique index on SKU
        builder.HasIndex(p => p.SKU)
            .IsUnique();

        // Index on Colour for filtering performance
        builder.HasIndex(p => p.Colour);

        builder.Property(p => p.CreatedAt)
            .IsRequired();
    }
}
