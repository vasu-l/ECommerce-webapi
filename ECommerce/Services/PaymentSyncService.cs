using ECommerce.Data.Models;
using ECommerce.Services.Interface;
using ECommerce.Repository.Interfaces;

namespace ECommerce.Services
{
    public class PaymentSyncService : IPaymentSyncService
    {
        private readonly IunitOfWork _unit;
        private readonly IXeroService _xeroService;
        private readonly ILogger<PaymentSyncService> _logger;

        public PaymentSyncService(IunitOfWork unit, IXeroService xeroService, ILogger<PaymentSyncService> logger)
        {
            _unit = unit;
            _xeroService = xeroService;
            _logger = logger;
        }

        public async Task PaypalPaymentAsync(string PaypalPaymentId, string OrderId, decimal amount, string email, int accountId)
        {
            var payment = await _unit.Payments.GetByPaypalOrderIdAsync(OrderId);

            if (payment == null)
            {
                _logger.LogWarning("No Payment record found for Paypal order {OrderId}",OrderId);
                return;
            }

            if (payment.Status == "Success")
            {
                _logger.LogInformation("Payment for Paypal order {OrderId} already synced.. Skipping..", OrderId);
                return;
            }

            payment.MarkSuccess(PaypalPaymentId);
            _unit.Payments.Update(payment);

            await _unit.SaveChangesAsync();

            _logger.LogInformation("Paypal payment {OrderId} marked success via webhook fallback..", OrderId);
            
        }

        public async Task XeroPaymentAsync(string xeroInvoiceId, string tenantId)
        {
            var payment = await _unit.Payments.GetByXeroInvoiceIdAsync(xeroInvoiceId);

            if (payment == null)
            {
                _logger.LogWarning("No payment record founf for Xero Invoice {InvoiceId}", xeroInvoiceId);
                return;
            }

            if(payment.Status == "Success")
            {
                _logger.LogInformation("Payment for Xero invoice {InvoiceId} already marked success. Skipping.", xeroInvoiceId);
                return;
            }

            try
            {
                payment.MarkSuccess($"xero-{xeroInvoiceId}");

                _unit.Payments.Update(payment);

                await _unit.SaveChangesAsync();

                _logger.LogInformation("Xero invoice {InvoiceId} payment synced to Payment record {PaymentId}", xeroInvoiceId, payment.Id);
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to sync Xero invoice {InvoiceId} to payment record", xeroInvoiceId);

                throw;
            }
        }

            
    }
}
