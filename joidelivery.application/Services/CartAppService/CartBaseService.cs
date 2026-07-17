using joidelivery.domain.DomainModels.Orders;
using joidelivery.domain.Interfaces.Repositories;
using joidelivery.domain.Models;
using joidelivery.infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace JoiDelivery.Services.CartAppService
{
    public abstract class CartBaseService<T> where T : Product
    {
        private readonly IProductRepository<T> _productRepository;
        private readonly ICartRepository _cartRepository;

        public CartBaseService(IProductRepository<T> productRepository, ICartRepository cartRepository)
        {
            _productRepository = productRepository;
            _cartRepository = cartRepository;
        }
        
        public async Task AddToCartAsync(Guid cartId, Guid productId, int quantity)
        {
            Cart cart = await _cartRepository.GetByIdAsync(cartId) ?? new Cart(Guid.NewGuid(), Guid.NewGuid(), "SYSTEM");

            var cartItem = await _productRepository.GetByIdAsync(productId) ?? throw new Exception("Product not found");
            cart.AddCartItem(productId, quantity, (decimal)cartItem.MaxRecommendedPrice);
            cart.UpdateTotalAmount();

            _cartRepository.Update(cart);
            // C#
            try
            {
                await _cartRepository.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                foreach (var entry in ex.Entries)
                {
                    Console.WriteLine("Entity: " + entry.Entity.GetType().FullName + " State: " + entry.State);
                    foreach (var p in entry.Properties)
                        Console.WriteLine($"{p.Metadata.Name}: Original={p.OriginalValue} | Current={p.CurrentValue}");
                }
                throw;
            }
        }

    }
}
