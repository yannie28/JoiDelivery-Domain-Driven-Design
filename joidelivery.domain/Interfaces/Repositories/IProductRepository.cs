using joidelivery.domain.Models;

namespace joidelivery.domain.Interfaces.Repositories
{
    public interface IProductRepository<T> : IBaseRepository<T>
        where T : Product
    {
        // product specific methods can be added here
    }
}
