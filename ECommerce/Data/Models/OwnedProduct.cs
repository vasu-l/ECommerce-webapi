namespace ECommerce.Data.Models
{
    public class OwnedProduct
    {
        public int Id { get; set; }
        public int AccountId {  get; set; }
        public int ProductId { get; set; }
        public DateTime AcquiredDate {  get; set; }
        public Decimal Price {  get; set; }
        public Product Product { get; set; }
        public Account Account { get; set; }

        private OwnedProduct() { }

        public OwnedProduct(int accountId, int productId, decimal price)
        {
            AccountId = accountId;
            ProductId = productId;
            Price = price;
            AcquiredDate = DateTime.UtcNow;
        }
    }
}
