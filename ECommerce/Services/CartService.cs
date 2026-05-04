using ECommerce.Constants;
using ECommerce.Data.Models;
using ECommerce.Repository.Interfaces;
using ECommerce.Services.Interface;

namespace ECommerce.Services
{
    public class CartService : ICartService
    {
        private readonly IunitOfWork _unit;

        public CartService(IunitOfWork unit)
        {
            _unit = unit;
        }

        public async Task AddToCart(int accountId, int productId, int quantity)
        {
            if (quantity <= 0) throw new ArgumentException(ValidationMessages.InvalidQuantity);

            var item = await _unit.Carts.GetItemAsync(accountId, productId);

            if (item != null)
            {
                item.AddQuantity(quantity);
                await _unit.Carts.UpdateAsync(item);
            }

            else
            {
                var cart = await _unit.Carts.GetCartByAccountIdAsync(accountId);

                if(cart == null)
                {
                    throw new Exception("Cart not found for this account");
                }

                var newItem = new CartItem(cart.Id, productId, quantity, accountId);

                await _unit.Carts.AddAsync(newItem);
            }

           
        }

        public async Task UpdateQuantity(int accountId, int productId, int quantity)
        {
            var item = await _unit.Carts.GetItemAsync(accountId, productId);
           
            if (item == null) throw new KeyNotFoundException("Cart item not found.");

            item.UpdateQuantity(quantity);

            await _unit.Carts.UpdateAsync(item);

            
        }

        public async Task RemoveFromCart(int accountId, int productId)
        {
            var item = await _unit.Carts.GetItemAsync(accountId, productId);

            await _unit.Carts.RemoveAsync(item);

            
        }

        public async Task<List<CartItem>> GetCart(int accountId)
        {
            return await _unit.Carts.GetCartAsync(accountId);
        }

        public async Task<decimal> GetTotal(int accountId)
        {
            var items = await _unit.Carts.GetCartAsync(accountId);

            return items.Sum(x => x.Product.Price * x.Quantity);
        }
    }
}


