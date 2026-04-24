using ECommerce.Data;
using ECommerce.Data.Models;
using ECommerce.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Repository
{
    public class WishlistRepository : IWishlistRepository
    {
        private readonly AppDbContext _context;

        public WishlistRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<Wishlist> GetByIdAsync(int wishlistId)
        {
            return await _context.Wishlists
                .FirstOrDefaultAsync(w => w.Id == wishlistId);
        }
        public async Task<WishlistItem> GetItemAsync(int wishlistId, int userId, int accountId, int productId)
        {
            return await _context.WishlistItems
                .FirstOrDefaultAsync(w =>
                    w.WishlistId == wishlistId &&
                    w.UserId == userId &&
                    w.AccountId == accountId &&
                    w.ProductId == productId);
        }


        public async Task<List<WishlistItem>> GetWishlistsAsync(int userId, int accountId)
        {
            return await _context.WishlistItems
                .Include(x => x.Product)
                .Where(x => x.UserId == userId)
                .ToListAsync();
        }

        public async Task<WishlistItem> GetItemAsync(int userId, int accountId, int productId)
        {
            return await _context.WishlistItems
                .FirstOrDefaultAsync(x => x.UserId == userId && x.AccountId == accountId && x.ProductId == productId);
        }

        public async Task AddAsync(WishlistItem item)
        {
            await _context.WishlistItems.AddAsync(item);
        }

        public async Task RemoveAsync(WishlistItem item)
        {
            _context.WishlistItems.Remove(item);
            await Task.CompletedTask;
        }
    }


}

