using joidelivery.domain.Models;
using joidelivery.domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace joidelivery.infrastructure.Repositories
{
    public class ProductRepository<T> : BaseRepository<T>, IProductRepository<T>
        where T : Product
    {
        public ProductRepository(JoiDeliveryDbContext context) : base(context)
        {
        }
    }
}
