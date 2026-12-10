using P7CreateRestApi.Domain;

namespace P7CreateRestApi.Repositories
{
    public interface ITradeRepository
    {
        Task<Trade> AddAsync(Trade trade);

        Task<Trade?> FindByIdAsync(int id);

        Task UpdateAsync(Trade trade);

        Task DeleteAsync(Trade trade);

        Task<List<Trade>> GetAllAsync();
    }
}
