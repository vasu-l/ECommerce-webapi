namespace ECommerce.Data.Models
{
    public class Account
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public int OwnerUserId { get; private set;  }
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public ICollection<UserAccount> Users { get; private set; } = new List<UserAccount>();
        public ICollection<Address> Addresses { get; private set; } = new List<Address>();
        public ICollection<CartItem> CartItems { get; set; }
        public Cart Cart {  get; private set; }
        public Wishlist Wishlist { get; private set; }
        protected Account() { }

        public Account(string name, int ownerUserId)
        {
            Name = name;
            OwnerUserId = ownerUserId;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }
        
        public void Deactivate()
        {
            IsActive = false;
        }
        public void TransferOwnership(int newOwnerUserId, string newAccountName)
        {
            OwnerUserId = newOwnerUserId;
            Name = newAccountName;
        }
    }
}
