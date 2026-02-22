using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.EntityConfigurations;

public class OrderLineEntityTypeConfiguration : IEntityTypeConfiguration<OrderLine>
{
    private const string DecimalType = "decimal(8, 2)";
    
    public void Configure(EntityTypeBuilder<OrderLine> builder)
    {
        builder
            .HasIndex(ol => new { ol.OrderId, ol.ProductId })
            .IsUnique();
        
        builder
            .Property(ol => ol.TotalLinePrice)
            .HasColumnType(DecimalType);
        
        builder
            .HasOne(ol => ol.Product)
            .WithMany(p => p.OrderLines)
            .HasForeignKey(ol => ol.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder
            .HasOne(ol => ol.Order)
            .WithMany(o => o.OrderLines)
            .HasForeignKey(ol => ol.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}