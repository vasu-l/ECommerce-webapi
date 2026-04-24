namespace ECommerce.Data.Models
{
    public class Cart
    {
        public int Id { get; private set; }
        public int AccountId {  get; private set; }
        public Account Account { get; private set; }  

        public ICollection<CartItem> Items { get; private set; } = new List<CartItem>();
        private Cart() { }
        public Cart(int accountId)
        {
            AccountId = accountId;
            
        }

        
    }
}
