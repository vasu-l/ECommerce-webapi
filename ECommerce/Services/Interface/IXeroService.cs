using ECommerce.Data.Models;

namespace ECommerce.Services.Interface
{
    public interface IXeroService
    {
        Task<string> CreateInvoice(Transaction transaction, string email);
        Task SaveIntegrationAsync(string code, int accountId);
        Task MarkInvoiceAsPaid(string invoiceId, decimal amount, string reference);
    }
}
