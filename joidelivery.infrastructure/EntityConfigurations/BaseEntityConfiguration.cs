using joidelivery.domain.DomainModels;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace joidelivery.infrastructure.EntityConfigurations
{
    public abstract class BaseEntityConfiguration<T> : IEntityTypeConfiguration<T>
        where T : BaseEntity
    {
        public virtual void Configure(EntityTypeBuilder<T> builder)
        {
            // Configure common properties from BaseEntity
            builder.Property(e => e.Id).IsRequired();
            builder.Property(e => e.DateTimeCreated).IsRequired();
            builder.Property(e => e.DateTimeUpdated).IsRequired();
            builder.Property(e => e.DateTimeProduced).IsRequired();

            // Configure created/updated by as shadow properties to avoid modifying domain model
            builder.Property<string>("CreatedBy").HasMaxLength(100);
            builder.Property<string>("UpdatedBy").HasMaxLength(100);
        }
    }
}
