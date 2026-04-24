using ECommerce.Data;
using ECommerce.Data.Models;
using ECommerce.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace ECommerce.Repository
{
    public class AddressRepository : IAddressRepository
    {
        private readonly AppDbContext _context;

        public AddressRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Address>> GetByAccountIdAsync(int accountId)
        {
            return await _context.Address
                .Where(x => x.AccountId == accountId)
                .ToListAsync();
        }

        public async Task<Address> GetByIdAsync(int id)
        {
            return await _context.Address.FindAsync(id);
        }

        public async Task AddAsync(Address address)
        {
            await _context.Address.AddAsync(address);
        }

        public async Task UpdateAsync(Address address)
        {
            _context.Address.Update(address);
            await Task.CompletedTask;
        }

        public async Task DeleteAsync(Address address)
        {
            _context.Address.Remove(address);
            await Task.CompletedTask;
        }

        public async Task ResetDefaultAsync(int accountId)
        {
            var address = await _context.Address
                .Where(x => x.AccountId == accountId && x.IsDefault)
                .ToListAsync();

            foreach (var addr in address)
            {
                addr.RemoveDefault();
            }
        }

        public async Task<Address?> GetDefaultAsync(int accountId)
        {
            return await _context.Address
                .FirstOrDefaultAsync(a => a.AccountId == accountId && a.IsDefault);
        }
    }
}
