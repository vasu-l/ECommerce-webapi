using ECommerce.Data;
using ECommerce.Data.Models;
using ECommerce.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace ECommerce.Repository
{
    public class AddressRepository : CrudBaseRepository<Address>, IAddressRepository
    {
        public AddressRepository(AppDbContext context) : base(context) { }

        public async Task<List<Address>> GetByAccountIdAsync(int accountId)
        {
            return await _dbSet
                .Where(x => x.AccountId == accountId)
                .ToListAsync();
        }

        
        public async Task ResetDefaultAsync(int accountId)
        {
            var addresses = await _dbSet
                .Where(x => x.AccountId == accountId && x.IsDefault)
                .ToListAsync();

            foreach (var address in addresses)
            {
                address.RemoveDefault();
            }
            await _dbContext.SaveChangesAsync();
        }

        public async Task<Address?> GetDefaultAsync(int accountId)
        {
            return await _dbSet.FirstOrDefaultAsync(a => a.AccountId == accountId && a.IsDefault);
        }
    }
}
