using joidelivery.domain.DomainModels.Outlets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace joidelivery.infrastructure.EntityConfigurations
{
    public class RestaurantConfiguration : BaseEntityConfiguration<Restaurant>
    {
        public override void Configure(EntityTypeBuilder<Restaurant> builder)
        {
            builder.ToTable("Restaurant");
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Name).IsRequired().HasMaxLength(200);
            builder.Property(r => r.Description).HasMaxLength(500);

            builder.HasMany(r => r.FoodProducts)
                   .WithOne()
                   .HasForeignKey("RefOutletId")
                   .IsRequired(false);

            base.Configure(builder);
        }
    }
}
