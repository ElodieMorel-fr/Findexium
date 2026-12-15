using Microsoft.EntityFrameworkCore.Storage;
using P7CreateRestApi.Data;

namespace P7CreateRestApi.Services
{
    public class TransactionManager : ITransactionManager
    {
        private readonly LocalDbContext _dbContext;
        public TransactionManager(LocalDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _dbContext.Database.BeginTransactionAsync();
        }
    }
}
