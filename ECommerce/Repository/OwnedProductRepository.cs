using ECommerce.Data;
using ECommerce.Data.Models;
using ECommerce.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Repository
{
    public class OwnedProductRepository : IOwnedProductRepository
    {
        private readonly AppDbContext _context;

        public OwnedProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(OwnedProduct ownedProduct)
        {
            await _context.OwnedProducts.AddAsync(ownedProduct);
        }

        public async Task<List<OwnedProduct>> GetByAccountAsync(int accountId)
        {
            return await _context.OwnedProducts
                .Include(x => x.Product)
                .Where(x => x.AccountId == accountId)
                .ToListAsync();
        }

        public async Task<List<OwnedProduct>> GetRecentAsync(int accountId)
        {
            return await _context.OwnedProducts
                .Include(x => x.Product)
                .Where(x => x.AccountId == accountId)
                .OrderByDescending(x => x.AcquiredDate)
                .Take(10)
                .ToListAsync();
        }


    }

}

