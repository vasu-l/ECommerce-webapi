using ECommerce.Data.Models;

namespace ECommerce.Repository.Interfaces
{
    public interface ICartRepository
    {
        Task<List<CartItem>> GetCartAsync(int accountId);
        Task<CartItem?> GetItemAsync(int accountId, int productId);
        Task AddAsync(CartItem item);
        Task UpdateAsync(CartItem item);
        Task RemoveAsync(CartItem item);
        Task ClearCartAsync(int accountId);
        Task CreateCartAsync(Cart cart);
        Task<Cart?> GetCartByAccountIdAsync(int accountId);
    }
}
