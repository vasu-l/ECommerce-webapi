using Microsoft.EntityFrameworkCore;
using ECommerce.Data;
using ECommerce.Repository.Interfaces;
using ECommerce.Data.Models;

namespace ECommerce.Repository
{
    public class XeroIntegrationRepository : IXeroIntegrationRepository
    {
        private readonly AppDbContext _context;

        public XeroIntegrationRepository(AppDbContext context)
        {
            _context = context;
        }
        
        public async Task<XeroAccount?> GetByAccountIdAsync(int accountId)
        {
            return await _context.XeroAccounts.FirstOrDefaultAsync(x => x.AccountId == accountId && x.IsActive);
        }

        public async Task AddAsync(XeroAccount account)
        {
            await _context.XeroAccounts.AddAsync(account);
            await _context.SaveChangesAsync();
        }

        public void Update(XeroAccount account)
        {
            _context.XeroAccounts.Update(account);
            _context.SaveChangesAsync();
        }

        public async Task<XeroAccount?> GetActiveAsync()
        {
            return await _context.XeroAccounts.FirstOrDefaultAsync(x =>x.IsActive);
        }


    }
}
