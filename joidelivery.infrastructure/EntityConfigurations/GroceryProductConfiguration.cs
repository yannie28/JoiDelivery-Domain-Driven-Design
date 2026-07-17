using joidelivery.domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace joidelivery.infrastructure.EntityConfigurations
{
    public class GroceryProductConfiguration : BaseEntityConfiguration<GroceryProduct>
    {
        public override void Configure(EntityTypeBuilder<GroceryProduct> builder)
        {
            builder.ToTable("GroceryProduct");
            builder.HasKey(p => p.Id);

            builder.Property(p => p.RefOutletId).IsRequired();
            builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
            builder.Property(p => p.MaxRecommendedPrice).HasColumnType("float");

            builder.Property(p => p.SellingPrice).HasColumnType("float");
            builder.Property(p => p.Weight).HasColumnType("float");
            builder.Property(p => p.ExpiryDate);
            builder.Property(p => p.Threshold);
            builder.Property(p => p.Discount).HasColumnType("float");

            base.Configure(builder);
        }
    }
}
