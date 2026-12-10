using Microsoft.EntityFrameworkCore;
using P7CreateRestApi.Data;
using P7CreateRestApi.Domain;

namespace P7CreateRestApi.Repositories
{
    public class RuleNameRepository : IRuleNameRepository
    {

        private readonly LocalDbContext _dbContext;
                
        public RuleNameRepository(LocalDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<RuleName> AddAsync(RuleName ruleName)
        {
            await _dbContext.RuleNames.AddAsync(ruleName);
            await _dbContext.SaveChangesAsync();

            return ruleName;
        }

        public async Task<RuleName?> FindByIdAsync(int id)
        {
            return await _dbContext.RuleNames.FindAsync(id);
        }

        public async Task UpdateAsync(RuleName ruleName)
        {
            _dbContext.RuleNames.Update(ruleName);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(RuleName ruleName)
        {
            _dbContext.RuleNames.Remove(ruleName);
            await _dbContext.SaveChangesAsync();

        }

        public async Task<List<RuleName>> GetAllAsync()
        {
            return await _dbContext.RuleNames.AsNoTracking().ToListAsync();
        }
    }
}
