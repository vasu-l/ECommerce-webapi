namespace ECommerce.Data.Models
{
    public class Payment
    {
        public int Id { get; private set; }
        public int AccountId { get; private set; }
        public int UserId {  get; private set; }
        public decimal Amount { get; private set; }
        public string Status { get; private set; }
        public string PaymentMethod { get; private set; }
        public int? TransactionId{ get; private set; }
        public string OrderId { get; private set; }
        public string? PayPalPaymentId { get; private set; }
        public string? XeroInvoiceId {  get; private set; }
        public DateTime CreatedAt { get; private set; }
        public Account Account { get; private set; }
        private Payment() { }

        public Payment(int accountId,int userId, decimal amount, string method, string orderId)
        {
            AccountId = accountId;
            UserId = userId;
            Amount = amount;
            PaymentMethod = method;
            OrderId = orderId;
            Status = "Pending";
            CreatedAt = DateTime.UtcNow;
        }

        public void MarkSuccess(string paymentId)
        {
            PayPalPaymentId = paymentId;
            Status = "Success";
        }

        public void MarkFailed()
        {
            Status = "Failed";
        }

        public void SetXeroInvoice(string invoiceId)
        {
            XeroInvoiceId = invoiceId;
        }

        public void SetTransactionId(int transactionId)
        {
            TransactionId = transactionId;  
        }
    }

}
