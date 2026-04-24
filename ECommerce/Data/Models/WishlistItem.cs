namespace ECommerce.Data.Models
{
    public class WishlistItem
    {
        public int Id { get; private set; }
       
        public int ProductId {  get; private set; }
        public int UserId {  get; private set; }
        public User User { get; private set; }
        public int AccountId {  get; private set; }
        public Account Account { get; private set; }
        public Product Product { get; private set; }
        public int WishlistId { get; private set; }
        public Wishlist Wishlist { get; private set; }
        protected WishlistItem() { }
        public WishlistItem(int wishlistId, int userId, int accountId, int productId)
        {
            WishlistId = wishlistId;
            ProductId = productId;
            UserId = userId;
            AccountId = accountId;
        }
    }
}
