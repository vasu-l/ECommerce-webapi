using ECommerce.Data;
using ECommerce.Data.Models;
using ECommerce.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Repository
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly AppDbContext _context;

        public PaymentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Payment payment)
        {
            await _context.Payments.AddAsync(payment); ;
        }
        /*
        public async Task<Payment> GetByOrderIdAsync(string orderId)
        {
            return await _context.Payments.FirstOrDefaultAsync(x => x.OrderId == orderId);
        }*/

        public async Task<Payment?> GetByPaypalOrderIdAsync(string paypalOrderId)
        {
            return await _context.Payments.FirstOrDefaultAsync(p => p.OrderId == paypalOrderId);

        }

        public async Task<Payment?> GetByXeroInvoiceIdAsync(string xeroInvoiceId)
        {
            return await _context.Payments.FirstOrDefaultAsync(p => p.XeroInvoiceId == xeroInvoiceId);
        }

        public void Update(Payment payment)
        {
            _context.Payments.Update(payment);
        }


    }
}
