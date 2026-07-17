using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using joidelivery.domain.DomainModels;

namespace joidelivery.domain.Interfaces.Repositories
{
    /// <summary>
    /// Generic repository contract for entities deriving from BaseEntity.
    /// </summary>
    public interface IBaseRepository<T>
        where T : BaseEntity
    {
        Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

        Task<List<T>> GetAllAsync(bool enableTracking = false, CancellationToken cancellationToken = default);

        Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate, bool enableTracking = false, CancellationToken cancellationToken = default);

        Task AddAsync(T entity, CancellationToken cancellationToken = default);

        Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);

        void Update(T entity);

        void Remove(T entity);

        void RemoveRange(IEnumerable<T> entities);

        Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
