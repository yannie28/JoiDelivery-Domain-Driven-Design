using System;
using joidelivery.domain.DomainModels.Orders;
using Xunit;

namespace joidelivery.unittest.DomainModels
{
    public class CartTests
    {
        [Fact]
        public void UpdateTotalAmount_Positive_ComputesCorrectTotal()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var outletId = Guid.NewGuid();
            var cart = new Cart(userId, outletId, "unit-test");

            cart.AddCartItem(Guid.NewGuid(), 3, 2.5m); // 7.5
            cart.AddCartItem(Guid.NewGuid(), 2, 1.25m); // 2.5

            // Act
            cart.UpdateTotalAmount();

            // Assert
            double expected = (double)(3 * 2.5m + 2 * 1.25m);
            Assert.Equal(expected, cart.TotalAmount, 5);
        }

        [Fact]
        public void UpdateTotalAmount_Negative_SetsZero()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var outletId = Guid.NewGuid();
            var cart = new Cart(userId, outletId, "unit-test-empty");

            // Act
            cart.UpdateTotalAmount();

            // Assert
            Assert.Equal(0d, cart.TotalAmount, 5);
        }
    }
}
