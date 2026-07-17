using joidelivery.domain.DomainModels;
using joidelivery.domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace joidelivery.infrastructure.Repositories
{
    /// <summary>
    /// Basic generic repository providing common EF Core operations for entities deriving from BaseEntity.
    /// </summary>
    public class BaseRepository<T> : IBaseRepository<T>
        where T : BaseEntity
    {
        protected readonly JoiDeliveryDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public BaseRepository(JoiDeliveryDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _dbSet = _context.Set<T>();
        }

        /// <summary>
        /// Returns a queryable for the entity set optionally enabling tracking.
        /// </summary>
        /// <param name="enableTracking">If true the returned IQueryable will track entities; otherwise it will be no-tracking.</param>
        protected IQueryable<T> Query(bool enableTracking = false)
        {
            return enableTracking ? _dbSet : _dbSet.AsNoTracking();
        }

        public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var result = await _dbSet.FindAsync(new object[] { id }, cancellationToken).ConfigureAwait(false);
            return result is T t ? t : null;
        }

        public virtual async Task<List<T>> GetAllAsync(bool enableTracking = false, CancellationToken cancellationToken = default)
        {
            return await Query(enableTracking).ToListAsync(cancellationToken).ConfigureAwait(false);
        }

        public virtual async Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate, bool enableTracking = false, CancellationToken cancellationToken = default)
        {
            return await Query(enableTracking).Where(predicate).ToListAsync(cancellationToken).ConfigureAwait(false);
        }

        public virtual async Task AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            await _dbSet.AddAsync(entity, cancellationToken).ConfigureAwait(false);
        }

        public virtual async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
        {
            if (entities == null) throw new ArgumentNullException(nameof(entities));
            await _dbSet.AddRangeAsync(entities, cancellationToken).ConfigureAwait(false);
        }

        public virtual void Update(T entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            _dbSet.Update(entity);
        }

        public virtual void Remove(T entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            _dbSet.Remove(entity);
        }

        public virtual void RemoveRange(IEnumerable<T> entities)
        {
            if (entities == null) throw new ArgumentNullException(nameof(entities));
            _dbSet.RemoveRange(entities);
        }

        public virtual async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AsNoTracking().AnyAsync(e => e.Id == id, cancellationToken).ConfigureAwait(false);
        }

        public virtual async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
