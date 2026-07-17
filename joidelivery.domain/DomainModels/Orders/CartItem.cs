using System;
using System.Collections.Generic;
using System.Text;

namespace joidelivery.domain.DomainModels.Orders
{
    public class CartItem : BaseEntity
    {
        public Cart Cart { get; private set; } = null!;
        public Guid RefProductId { get; private set; }
        public int Quantity { get; private set; }
        public decimal Price { get; private set; }

        private CartItem()
            : base(Guid.Empty, default, default, string.Empty, string.Empty)
        { }

        internal CartItem(Cart cart, Guid refProductId, int quantity, decimal price)
            : base(Guid.NewGuid(), cart.DateTimeCreated, cart.DateTimeUpdated, cart.CreatedBy, cart.UpdatedBy)
        {
            Cart = cart;
            RefProductId = refProductId;
            Quantity = quantity;
            Price = price;
        }

    }
}
