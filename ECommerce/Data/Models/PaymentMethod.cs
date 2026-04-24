namespace ECommerce.Data.Models
{
    public class PaymentMethod
    {
        public int Id { get; private set; }
        public int AccountId { get; private set; }

        public string Type { get; private set; } 
        public string ProviderToken { get; private set; } 
        public Account Account { get; private set; }
        public bool IsDefault { get; private set; }
        private PaymentMethod() { }
        public PaymentMethod(int accountId, string type, string token)
        {
            AccountId = accountId;
            Type = type;
            ProviderToken = token;
        }

    }
}
