using joidelivery.domain.DomainModels.Orders;
using joidelivery.domain.Interfaces.Repositories;

namespace joidelivery.infrastructure.Repositories
{
    public class CartRepository : BaseRepository<Cart>, ICartRepository
    {
        public CartRepository(JoiDeliveryDbContext context) : base(context)
        {
        }
    }
}
