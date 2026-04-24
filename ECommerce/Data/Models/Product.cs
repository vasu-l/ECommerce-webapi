namespace ECommerce.Data.Models
{
    public class Product
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public Decimal Price { get; private set; }
        public int Stock {  get; private set; }
        public string Category {  get; private set; }
        public string ImageUrl {  get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public bool IsActive {  get; private set; }

        public ICollection<CartItem> CartItems { get; set; }
        protected Product() { }
        public Product(string name, string description, decimal price, int stock, string category, string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new Exception("Product name is required");

            if (string.IsNullOrWhiteSpace(description))
                throw new Exception("Product description is required");

            if (price <= 0)
                throw new Exception("Price must be greater than 0");

            if (stock < 0)
                throw new Exception("Stock cannot be negative");

            if (string.IsNullOrWhiteSpace(category))
                throw new Exception("Category is required");

            if (string.IsNullOrWhiteSpace(imageUrl))
                throw new Exception("Image URL is required");

            Name = name;
            Description = description;
            Price = price;
            Stock = stock;
            Category = category;
            ImageUrl = imageUrl;

        }

        public void Updatestock(int quantity)
        {
            Stock = quantity;
        }

        public void UpdatePrice(decimal price)
        {
            Price = price;
        }

        public void ReduceStock(int quantity)
        {
            if (quantity <= 0)
                throw new Exception("Invalid qunatity");

            if (Stock < quantity)
                throw new Exception("Out of Stock");

            Stock -= quantity;
        }

        public void IncreaseStock(int quantity)
        {
            if (quantity <= 0)
                throw new Exception("Invalid Quantity");

            Stock += quantity;
        }

        public void UpdateDetails(string name , string description,string category, string imageUrl)
        {
            Name = Name; 
            Description = description;
            Category = category;
            ImageUrl = imageUrl;
        }
            
    }
}
