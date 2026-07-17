using joidelivery.domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace joidelivery.infrastructure.EntityConfigurations
{
    public class FoodProductConfiguration : BaseEntityConfiguration<FoodProduct>
    {
        public override void Configure(EntityTypeBuilder<FoodProduct> builder)
        {
            builder.ToTable("FoodProduct");
            builder.HasKey(p => p.Id);

            builder.Property(p => p.RefOutletId).IsRequired();
            builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
            builder.Property(p => p.MaxRecommendedPrice).HasColumnType("float");

            base.Configure(builder);
        }
    }
}
