using joidelivery.domain.DomainModels.Outlets;
using System;

namespace joidelivery.domain.Models
{
    public class GroceryProduct : Product
    {
        public float Weight { get; private set; }
        public int ExpiryDate { get; private set; }
        public int Threshold { get; private set; }
        public int AvailableStock { private get; set; }
        public float Discount { get; private set; }
        public float SellingPrice { get; private set; }

        // Parameterless constructor for EF Core
        protected GroceryProduct() { }

        public GroceryProduct(Guid id, DateTimeOffset dateTimeCreated, DateTimeOffset dateTimeUpdated, string createdBy, string updatedBy,
                              Guid refOutletId, string name, float maxRecommendedPrice, float sellingPrice,
                              float weight, int expiryDate, int threshold, float discount)
            : base(id, dateTimeCreated, dateTimeUpdated, createdBy, updatedBy, refOutletId, name, maxRecommendedPrice)
        {
            Weight = weight;
            ExpiryDate = expiryDate;
            Threshold = threshold;
            Discount = discount;
            SellingPrice = sellingPrice;
        }
    }
}
