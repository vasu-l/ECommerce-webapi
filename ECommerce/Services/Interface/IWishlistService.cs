using ECommerce.Data.Models;

namespace ECommerce.Services.Interface
{
    public interface IWishlistService
    {
        Task Add(int wishlistId, int userId,int accountId, int productId);

        Task Remove(int wishlistId, int userId,int accountId, int productId);

        Task<List<WishlistItem>> Get(int userId, int accountId);

        Task MoveToCart(int wishlistId, int userId, int accountId, int productId);
    }
}
