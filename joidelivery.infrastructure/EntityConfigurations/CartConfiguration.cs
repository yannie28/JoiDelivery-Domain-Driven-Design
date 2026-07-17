using joidelivery.domain.DomainModels.Orders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace joidelivery.infrastructure.EntityConfigurations
{
    public class CartConfiguration : BaseEntityConfiguration<Cart>
    {
        public override void Configure(EntityTypeBuilder<Cart> builder)
        {
            builder.ToTable("Cart");
            builder.HasKey(c => c.Id);

            builder.Property(c => c.RefUserId).IsRequired();
            builder.Property(c => c.RefOutletId).IsRequired();
            builder.Property(c => c.TotalAmount).HasColumnType("float");

            builder.HasMany(c => c.CartItems)
                   .WithOne(ci => ci.Cart)
                   .HasForeignKey("CartId")
                   .IsRequired();

            // apply base/common configuration
            base.Configure(builder);
        }
    }
}
