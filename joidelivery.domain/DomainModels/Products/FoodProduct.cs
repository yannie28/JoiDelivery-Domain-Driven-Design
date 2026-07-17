using joidelivery.domain.Models;
using System;

namespace joidelivery.domain.Models
{
    public class FoodProduct : Product
    {
        // Parameterless constructor for EF Core
        protected FoodProduct() { }

        public FoodProduct(Guid id, DateTimeOffset dateTimeCreated, DateTimeOffset dateTimeUpdated, string createdBy, string updatedBy,
                           Guid refOutletId, string name, float maxRecommendedPrice, float sellingPrice)
            : base(id, dateTimeCreated, dateTimeUpdated, createdBy, updatedBy, refOutletId, name, maxRecommendedPrice)
        {
        }
    }
}