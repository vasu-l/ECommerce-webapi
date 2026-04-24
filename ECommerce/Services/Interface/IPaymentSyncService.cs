using System.Globalization;

namespace ECommerce.Services.Interface
{
    public interface IPaymentSyncService
    {
        Task PaypalPaymentAsync(string PayPalPaymentId, string OrderId, decimal amount, string email, int accountId);
        Task XeroPaymentAsync(string xeroInvoiceId, string tenantId);
    }
}
