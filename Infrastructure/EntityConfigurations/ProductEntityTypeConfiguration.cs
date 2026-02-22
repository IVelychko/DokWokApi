using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityConfigurations;

public class ProductEntityTypeConfiguration : IEntityTypeConfiguration<Product>
{
    private const string DecimalType = "decimal(8, 2)";
    
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder
            .HasIndex(p => p.Name)
            .IsUnique();
        
        builder
            .Property(p => p.Price)
            .HasColumnType(DecimalType);
        
        builder
            .Property(p => p.Weight)
            .HasColumnType(DecimalType);

        builder
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}