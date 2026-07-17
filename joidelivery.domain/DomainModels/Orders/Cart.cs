using joidelivery.domain.DomainModels.SeedWork;
using System;
using System.Collections.Generic;
using System.Xml.Schema;

namespace joidelivery.domain.DomainModels.Orders
{
    public class Cart : BaseEntity, IAggregateRoot
    {
        public Guid RefUserId { get; private set; }
        public Guid RefOutletId { get; private set; }
        public List<CartItem> CartItems { get; private set; } = new List<CartItem>();
        public double TotalAmount { get; private set; }

        public Cart(Guid refUserId, Guid refOutletId, string createdBy)
            : base(Guid.NewGuid(), DateTimeOffset.UtcNow, DateTimeOffset.UtcNow, createdBy, createdBy)
        {
            RefUserId = refUserId;
            RefOutletId = refOutletId;
        }

        public Cart(Guid Id, Guid refUserId, Guid refOutletId, string createdBy, DateTimeOffset datimeCreated, DateTimeOffset dateTimeUpdated)
            : base(Id, datimeCreated, dateTimeUpdated, createdBy, createdBy)
        {
            RefUserId = refUserId;
            RefOutletId = refOutletId;
        }

        public void AddCartItem(Guid refProductId, int quantity, decimal price)
        {
            CartItems.Add(new CartItem(this, refProductId, quantity, price));
        }

        public void UpdateTotalAmount()
        {
            TotalAmount = 0;
            foreach (var item in CartItems)
            {
                TotalAmount += (double)(item.Price * item.Quantity);
            }
        }
    }
}