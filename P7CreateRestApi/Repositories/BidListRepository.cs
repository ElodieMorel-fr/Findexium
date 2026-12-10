using Microsoft.EntityFrameworkCore;
using P7CreateRestApi.Data;
using P7CreateRestApi.Domain;

namespace P7CreateRestApi.Repositories
{
    public class BidListRepository : IBidListRepository
    {
        private readonly LocalDbContext _dbContext;

        public BidListRepository(LocalDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<BidList> AddAsync(BidList bidList)
        {           
            await _dbContext.BidLists.AddAsync(bidList);
            await _dbContext.SaveChangesAsync();

            return bidList;

        }
        
        public async Task<BidList?> FindByIdAsync(int id)
        {
            return await _dbContext.BidLists.FindAsync(id);
        }

        public async Task UpdateAsync(BidList bidList)
        {
            _dbContext.BidLists.Update(bidList);
            await _dbContext.SaveChangesAsync();            
        }

        public async Task DeleteAsync(BidList bidList)
        {
            _dbContext.BidLists.Remove(bidList);
            await _dbContext.SaveChangesAsync();
                
        }

        public async Task<List<BidList>> GetAllAsync() 
        {            
            return await _dbContext.BidLists.AsNoTracking().ToListAsync();
        }
    }
}
