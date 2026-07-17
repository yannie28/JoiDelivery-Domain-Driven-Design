namespace JoiDelivery.Interfaces
{
    public interface IGroceryCartService
    {
        Task AddToCartAsync(Guid cartId, Guid productId, int quantity);
    }
}
