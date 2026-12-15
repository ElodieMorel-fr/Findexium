using Microsoft.EntityFrameworkCore.Storage;

namespace P7CreateRestApi.Services
{
    public interface ITransactionManager
    {
        Task<IDbContextTransaction> BeginTransactionAsync();
    }
}
