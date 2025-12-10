using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EVA.Domain.Entities;

namespace EVA.Persistence.Configurations
{
    public class OrderConfiguration : BaseConfiguration<Order>
    {
        public override void Configure(EntityTypeBuilder<Order> builder)
        {
            base.Configure(builder);
            
            builder.Property(x => x.OrderNumber).IsRequired().HasMaxLength(50);
            builder.Property(x => x.TotalAmount).HasPrecision(18, 2);
            builder.Property(x => x.ShippingAddress).IsRequired().HasMaxLength(500);
            builder.Property(x => x.OrderStatus).HasMaxLength(50);
            
            builder.HasIndex(x => x.OrderNumber).IsUnique();
            
            builder.HasOne(x => x.AppUser)
                   .WithMany(x => x.Orders)
                   .HasForeignKey(x => x.AppUserId)
                   .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.SetNull);
        }
    }
}

