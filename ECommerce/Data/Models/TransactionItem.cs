namespace ECommerce.Data.Models
{
    public class TransactionItem
    {
        public int Id { get; private set; }
        public int TransactionId { get; private set; }
        public int ProductId { get; private set; }
        public int Quantity { get; private set; }
        public decimal Price { get; private set; }
        public Product Product { get; private set; }
        public Transaction Transaction { get; private set; }
        private TransactionItem() { }

        public TransactionItem(int transactionId, int productId, int qty, decimal price)
        {
            TransactionId = transactionId;
            ProductId = productId;
            Quantity = qty;
            Price = price;
        }
    }

}
