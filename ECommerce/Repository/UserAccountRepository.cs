using ECommerce.Data;
using ECommerce.Data.Models;
using ECommerce.Data.Models.Enums;
using ECommerce.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Repository
{
    public class UserAccountRepository : CrudBaseRepository<UserAccount>, IUserAccountRepository
    {
        public UserAccountRepository(AppDbContext context) : base(context) { }
        
        public async Task<UserAccount> GetUserAccountAsync(int userId, int accountId)
        {
            return await _dbContext.UserAccounts.FirstOrDefaultAsync(x => x.UserId == userId && x.AccountId == accountId);
        }

        public async Task AddUserToAccountAsync(UserAccount userAccount)
        {
            await _dbSet.AddAsync(userAccount);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateRoleAsync(UserAccount userAccount)
        {
            _dbSet.Update(userAccount);

            await _dbContext.SaveChangesAsync();
        }

        public async Task RemoveUserAsync(UserAccount userAccount)
        {
            _dbSet.Remove(userAccount);
            await _dbContext.SaveChangesAsync();
        }

        
    }

}

