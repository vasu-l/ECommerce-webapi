using ECommerce.Data;
using ECommerce.Data.Models;
using ECommerce.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Repository
{
    public class AccountRepository : IAccountRepository
    {
        private readonly AppDbContext _context;

        public AccountRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Account> GetByIdAsync(int accountId)
        {
            return await _context.Accounts.FindAsync(accountId);

        }

        public async Task<List<Account>> GetAllAsync()
        {
            return await _context.Accounts.ToListAsync();

        }
        public async Task<Account> GetByUserIdAsync(int userId)
        {
            var mapping = await _context.UserAccounts.FirstOrDefaultAsync(x => x.UserId == userId);

            if (mapping == null)
                return null;

            return await _context.Accounts
                .FirstOrDefaultAsync(a => a.Id == mapping.AccountId);
        }

        public async Task AddAsync(Account account)
        {
            await _context.Accounts.AddAsync(account);
        }

        public void Update(Account account)
        {
            _context.Accounts.Update(account);
        }
    }

}
