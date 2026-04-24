using ECommerce.Data.Models;

namespace ECommerce.Repository.Interfaces
{
    public interface IWishlistRepository
    {
        Task<List<WishlistItem>> GetWishlistsAsync(int userId, int accountId);
        
        Task<WishlistItem> GetItemAsync(int wishlistId, int userId,int accountId, int productId);
        Task AddAsync(WishlistItem item);
        Task RemoveAsync(WishlistItem item);
        Task<Wishlist> GetByIdAsync(int wishlistId);

    }
}
