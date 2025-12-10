using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EVA.Domain.Entities;

namespace EVA.Persistence.Configurations
{
    public class ProductAttributeValueConfiguration : BaseConfiguration<ProductAttributeValue>
    {
        public override void Configure(EntityTypeBuilder<ProductAttributeValue> builder)
        {
            base.Configure(builder);
            
            builder.Property(x => x.Value).IsRequired().HasMaxLength(500);
            
            builder.HasOne(x => x.Product)
                   .WithMany(x => x.ProductAttributeValues)
                   .HasForeignKey(x => x.ProductId)
                   .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Cascade);
                   
            builder.HasOne(x => x.Attribute)
                   .WithMany(x => x.ProductAttributeValues)
                   .HasForeignKey(x => x.AttributeId)
                   .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.Restrict);
                   
            // Bir ürün için aynı özellik sadece bir kez tanımlanabilir
            builder.HasIndex(x => new { x.ProductId, x.AttributeId }).IsUnique();
        }
    }
}

