using joidelivery.domain.DomainModels.Outlets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace joidelivery.infrastructure.EntityConfigurations
{
    public class GroceryStoreConfiguration : BaseEntityConfiguration<GroceryStore>
    {
        public override void Configure(EntityTypeBuilder<GroceryStore> builder)
        {
            builder.ToTable("GroceryStore");
            builder.HasKey(s => s.Id);

            builder.Property(s => s.Name).IsRequired().HasMaxLength(200);
            builder.Property(s => s.Description).HasMaxLength(500);

            builder.HasMany(s => s.GroceryProducts)
                   .WithOne()
                   .HasForeignKey("RefOutletId")
                   .IsRequired(false);

            base.Configure(builder);
        }
    }
}
