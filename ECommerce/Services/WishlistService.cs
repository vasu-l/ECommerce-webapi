using ECommerce.Data.Models;
using ECommerce.Repository.Interfaces;
using ECommerce.Services.Interface;

namespace ECommerce.Services
{
    public class WishlistService : IWishlistService
    {
        private readonly IunitOfWork _unitOfWork;

        public WishlistService(IunitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Add(int wishlistId, int userId, int accountId, int productId)
        {
            var wishlist = await _unitOfWork.Wishlist.GetByIdAsync(wishlistId);

            if (wishlist == null || wishlist.AccountId != accountId)
                throw new Exception("Invalid wishlist access");

            var existing = await _unitOfWork.Wishlist.GetItemAsync(wishlistId, userId, accountId, productId);

            if (existing != null)
                throw new InvalidOperationException("Product already in wishlist.");

            var item = new WishlistItem(wishlistId, userId, accountId, productId);

            await _unitOfWork.Wishlist.AddAsync(item);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Remove(int wishlistId, int userId, int accountId, int productId)
        {
            var item = await _unitOfWork.Wishlist.GetItemAsync(wishlistId, userId, accountId, productId);

            if (item == null)
                throw new KeyNotFoundException("Wishlist item not found.");

            await _unitOfWork.Wishlist.RemoveAsync(item);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<List<WishlistItem>> Get(int userId, int accountId)
        {
            return await _unitOfWork.Wishlist.GetWishlistsAsync(userId, accountId);
        }

        public async Task MoveToCart(int wishlistId, int userId, int accountId, int productId)
        {
            var item = await _unitOfWork.Wishlist.GetItemAsync(wishlistId, userId,accountId, productId);

            if (item == null)
                throw new KeyNotFoundException("Wishlist item not found.");

            var cartItem = await _unitOfWork.Carts.GetItemAsync(accountId, productId);

            if (cartItem != null)
            {
                cartItem.AddQuantity(1);
                await _unitOfWork.Carts.UpdateAsync(cartItem);
            }

            else
            {
                var cart = await _unitOfWork.Carts.GetCartByAccountIdAsync(accountId);

                if(cart == null)
                {
                    throw new Exception("Card not found for this account");

                }

                var newCartItem = new CartItem(cart.Id, productId, 1, accountId);

                await _unitOfWork.Carts.AddAsync(newCartItem);
            }

            await _unitOfWork.Wishlist.RemoveAsync(item);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}