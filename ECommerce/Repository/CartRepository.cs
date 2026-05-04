using ECommerce.Data;
using ECommerce.Data.Models;
using ECommerce.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Repository
{
    public class CartRepository : CrudBaseRepository<Cart>, ICartRepository
    {
        public CartRepository(AppDbContext context) : base(context) { }
       
        public async Task<List<CartItem>> GetCartAsync(int accountId)
        {
            return await _dbContext.CartItems
                .Include(x => x.Product)
                .Where(x => x.AccountId == accountId)
                .ToListAsync();
        }

        public async Task<CartItem> GetItemAsync(int accountId, int productId)
        {
            return await _dbContext.CartItems.FirstOrDefaultAsync(x => x.AccountId == accountId && x.ProductId == productId);
        }

        public async Task AddAsync(CartItem item)
        {
            await _dbContext.CartItems.AddAsync(item);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(CartItem item)
        {
            _dbContext.CartItems.Update(item);
            await Task.CompletedTask;
        }

        public async Task RemoveAsync(CartItem item)
        {
            _dbContext.CartItems.Remove(item);
            await _dbContext.SaveChangesAsync();
        }

        public async Task ClearCartAsync(int accountId)
        {
            var items = await _dbContext.CartItems
                .Where(x => x.AccountId == accountId)
                .ToListAsync();

            _dbContext.CartItems.RemoveRange(items);

            await _dbContext.SaveChangesAsync();
        }

        public async Task CreateCartAsync(Cart cart)
        {
            await _dbContext.Carts.AddAsync(cart);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<Cart?> GetCartByAccountIdAsync(int accountId)
        {
            return await _dbContext.Carts
                .FirstOrDefaultAsync(c => c.AccountId == accountId);
        }
    }
}
