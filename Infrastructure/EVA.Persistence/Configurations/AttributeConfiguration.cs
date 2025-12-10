using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using EVA.Domain.Entities;

namespace EVA.Persistence.Configurations
{
    public class AttributeConfiguration : BaseConfiguration<EVA.Domain.Entities.Attribute>
    {
        public override void Configure(EntityTypeBuilder<EVA.Domain.Entities.Attribute> builder)
        {
            base.Configure(builder);
            
            builder.ToTable("Attributes");
            
            builder.Property(x => x.AttributeName).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Description).HasMaxLength(500);
            builder.Property(x => x.DataType).IsRequired().HasMaxLength(50);
            builder.Property(x => x.Unit).HasMaxLength(50);
            
            builder.HasOne(x => x.Category)
                   .WithMany(x => x.Attributes)
                   .HasForeignKey(x => x.CategoryId)
                   .OnDelete(Microsoft.EntityFrameworkCore.DeleteBehavior.SetNull);
        }
    }
}

