using Microsoft.EntityFrameworkCore.Storage;
using P7CreateRestApi.Data;
using System.Diagnostics.CodeAnalysis;

namespace P7CreateRestApi.Services
{
    [ExcludeFromCodeCoverage]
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
