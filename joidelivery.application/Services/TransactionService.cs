using joidelivery.infrastructure;
using JoiDelivery.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace JoiDelivery.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly JoiDeliveryDbContext _dbContext;

        public TransactionService(JoiDeliveryDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task InTransactionScope(Func<IDbContextTransaction, Task> action)
        {
            var excecutionStrategy = _dbContext.Database.CreateExecutionStrategy();
            await excecutionStrategy.ExecuteAsync(async () =>
            {
                await using var transaction = await _dbContext.Database.BeginTransactionAsync();
                try
                {
                    await action(transaction);
                    await _dbContext.SaveChangesAsync();
                    await transaction.CommitAsync();
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            });
        }
    }
}
