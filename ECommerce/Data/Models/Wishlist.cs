namespace ECommerce.Data.Models
{
    public class Wishlist
    {
        public int Id { get; private set; }
        public int AccountId {  get; private set; }
        public ICollection<WishlistItem> Items { get; private set; } = new List<WishlistItem>();
        public Account Account { get; private set; }  

        private Wishlist() { }
        public Wishlist(int accountId)
        {
            AccountId = accountId;
        }
    }
}
