using ECommerce.Data;
using ECommerce.Data.Models;
using ECommerce.Data.Models.Enums;
using ECommerce.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Repository
{
    public class UserAccountRepository : IUserAccountRepository
    {
        private readonly AppDbContext _context;

        public UserAccountRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UserAccount> GetUserAccountAsync(int userId, int accountId)
        {
            return await _context.UserAccounts.FirstOrDefaultAsync(x => x.UserId == userId && x.AccountId == accountId);
        }

        public async Task AddUserToAccountAsync(UserAccount userAccount)
        {
            await _context.UserAccounts.AddAsync(userAccount);
        }

        public async Task UpdateRoleAsync(UserAccount userAccount)
        {
            _context.UserAccounts.Update(userAccount);

            await Task.CompletedTask;
        }

        public async Task RemoveUserAsync(UserAccount userAccount)
        {
            _context.UserAccounts.Remove(userAccount);
            await Task.CompletedTask;
        }

        public async Task AddAsync(UserAccount userAccount)
        {
            _context.UserAccounts.AddAsync(userAccount);
        }
    }

}

