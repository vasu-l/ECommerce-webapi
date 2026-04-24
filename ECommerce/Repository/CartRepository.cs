using ECommerce.Data;
using ECommerce.Data.Models;
using ECommerce.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Repository
{
    public class CartRepository : ICartRepository
    {
        private readonly AppDbContext _context;

        public CartRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<CartItem>> GetCartAsync(int accountId)
        {
            return await _context.CartItems
                .Include(x => x.Product)
                .Where(x => x.AccountId == accountId)
                .ToListAsync();
        }

        public async Task<CartItem> GetItemAsync(int accountId, int productId)
        {
            return await _context.CartItems.FirstOrDefaultAsync(x => x.AccountId == accountId && x.ProductId == productId);
        }

        public async Task AddAsync(CartItem item)
        {
            await _context.CartItems.AddAsync(item);
        }

        public async Task UpdateAsync(CartItem item)
        {
            _context.CartItems.Update(item);
            await Task.CompletedTask;
        }

        public async Task RemoveAsync(CartItem item)
        {
            _context.CartItems.Remove(item);
            await Task.CompletedTask;
        }

        public async Task ClearCartAsync(int accountId)
        {
            var items = await _context.CartItems
                .Where(x => x.AccountId == accountId)
                .ToListAsync();

            _context.CartItems.RemoveRange(items);

            await _context.SaveChangesAsync();
        }

        public async Task CreateCartAsync(Cart cart)
        {
            await _context.Carts.AddAsync(cart);
        }

        public async Task<Cart?> GetCartByAccountIdAsync(int accountId)
        {
            return await _context.Carts
                .FirstOrDefaultAsync(c => c.AccountId == accountId);
        }
    }
}
