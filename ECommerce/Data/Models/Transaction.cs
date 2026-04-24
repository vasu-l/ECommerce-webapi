using ECommerce.Data.Models.Enums;

namespace ECommerce.Data.Models
{
    public class Transaction
    {
        public int Id { get; private set; }
        public int AccountId { get; private set; }
        public int UserId { get; private set; }
        public int AddressId {  get; private set; }
        public Address? Address { get; private set; }

        public decimal TotalAmount { get; private set; }
        public TransactionStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public Account Account {  get; private set; }
        public User User { get; private set; }
        public ICollection<TransactionItem> Items { get; private set; } = new List<TransactionItem>();

        protected Transaction() { }

        public Transaction(int accountId,int userId,int addressId, decimal total)
        {
            if (total < 0)
            {
                throw new ArgumentException("Total cannot be negative");
            }

            AccountId = accountId;
            UserId = userId;
            AddressId = addressId;
            TotalAmount = total;
            Status = TransactionStatus.Pending;
            CreatedAt = DateTime.UtcNow;
        }

        public void Confirm()
        {
            if (Status != TransactionStatus.Pending)
            {
                throw new InvalidOperationException($"Cannot Confirm. Current status: {Status}");
            }

            Status = TransactionStatus.Confirmed;
        }

        public void Process()
        {
            if (Status != TransactionStatus.Confirmed)
            {
                throw new InvalidOperationException($"Cannot process. Current status: {Status}");
            }

            Status = TransactionStatus.Processing;
        }

        public void Ship()
        {
            if (Status != TransactionStatus.Processing)
                throw new InvalidOperationException($"Cannot ship. Current status: {Status}");

            Status = TransactionStatus.Shipped;
        }

        public void Deliver()
        {
            if (Status != TransactionStatus.Shipped)
                throw new InvalidOperationException($"Cannot deliver. Current status: {Status}");

            Status = TransactionStatus.Delivered;
        }

        public void Cancel()
        {
            if (Status == TransactionStatus.Delivered)
                throw new InvalidOperationException("Cannot cancel a delivered order");

            if (Status == TransactionStatus.Cancelled)
                throw new InvalidOperationException("Order is already cancelled.");
            
            Status = TransactionStatus.Cancelled;
        }

        public void Refund()
        {
            if (Status != TransactionStatus.Cancelled)
                throw new InvalidOperationException("Refund is only allowed after cancellation");

            Status = TransactionStatus.Refunded;
        }

        public void AddItem(TransactionItem item)
        {
            Items.Add(item);
        }
    }

}
