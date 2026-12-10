using P7CreateRestApi.Domain;

namespace P7CreateRestApi.Repositories
{
    public interface IBidListRepository
    {
        Task<BidList> AddAsync(BidList bidList);

        Task<BidList?> FindByIdAsync(int id);

        Task UpdateAsync(BidList bidList);

        Task DeleteAsync(BidList bidList);

        Task<List<BidList>> GetAllAsync();
    }
}
