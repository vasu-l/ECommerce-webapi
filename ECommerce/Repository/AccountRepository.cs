using ECommerce.Data;
using ECommerce.Data.Models;
using ECommerce.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Repository
{
    public class AccountRepository : CrudBaseRepository<Account>, IAccountRepository
    {
        public AccountRepository(AppDbContext context) : base(context) { }

        public async Task<Account> GetByUserIdAsync(int userId)
        {
            var mapping = await _dbContext.UserAccounts.FirstOrDefaultAsync(x => x.UserId == userId);

            if (mapping == null)
                return null;

            return await _dbSet.FirstOrDefaultAsync(a => a.Id == mapping.AccountId);
        }

        public async Task UpdateAccountAsync(Account account)
        {
            _dbSet.Update(account);
            await _dbContext.SaveChangesAsync(); 
        }

    }

}
