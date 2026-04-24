namespace ECommerce.Data.Models
{
    public class CartItem
    {
        public int Id { get; private set; }
        public int CartId {  get; private set; }
        public Cart Cart { get; private set; }

        public int AccountId { get; private set; }
        public Account Account { get; private set; }
        public int ProductId {  get; private set; }
        public int Quantity {  get; private set; }
        public Product Product { get; private set; }
        protected CartItem() { }
        public CartItem(int cartId, int productId, int quantity, int accountId)
        {
            CartId = cartId;
            AccountId = accountId;
            ProductId = productId;
            Quantity = quantity;
        }

        public void UpdateQuantity(int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException("Quantity must be greater than zero.");
            }

            Quantity = quantity;
        }

        public void AddQuantity(int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Amount must be greater than zero.");
            }

            Quantity += amount;
        }
    }
}
