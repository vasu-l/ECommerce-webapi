using ECommerce.Data;
using ECommerce.Data.Models;
using ECommerce.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Repository
{
    public class PaymentRepository : CrudBaseRepository<Payment>, IPaymentRepository
    {

        public PaymentRepository(AppDbContext context) : base(context) { }
        

        public async Task<Payment?> GetByPaypalOrderIdAsync(string paypalOrderId)
        {
            return await _dbSet.FirstOrDefaultAsync(p => p.OrderId == paypalOrderId);

        }

        public async Task<Payment?> GetByXeroInvoiceIdAsync(string xeroInvoiceId)
        {
            return await _dbSet.FirstOrDefaultAsync(p => p.XeroInvoiceId == xeroInvoiceId);
        }

        


    }
}
