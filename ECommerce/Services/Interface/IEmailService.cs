using Razorpay.Api;
using ECommerce.Data.Models.DTO;

namespace ECommerce.Services.Interface
{
    public interface IEmailService
    {
        Task SendInvoiceAsync(InvoiceDto invoice);
        Task SendAdminRoleEmailAsync(AdminRoleEmailDto dto);
        Task SendPaymentFailedAsync(PaymentFailedDto paymentFailed);
    }
}
