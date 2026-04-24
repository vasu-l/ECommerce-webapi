using ECommerce.Data.Models;

namespace ECommerce.Repository.Interfaces
{
    public interface IPaymentRepository
    {
        Task AddAsync(Payment payment);
    //    Task<Payment> GetByOrderIdAsync(string orderId);
        Task<Payment?> GetByPaypalOrderIdAsync(string paypalOrderId);
        Task<Payment?> GetByXeroInvoiceIdAsync(string xeroInvoiceId);
        void Update(Payment payment);
    }
}
