using ECommerce.Data.Models;

namespace ECommerce.Services.Interface
{
    public interface ICartService
    {
        Task AddToCart(int accountId, int productId, int quantity);

        Task UpdateQuantity(int accountId, int productId, int quantity);

        Task RemoveFromCart(int accountId, int productId);

        Task<List<CartItem>> GetCart(int accountId);

        Task<decimal> GetTotal(int accountId);
    }
}
