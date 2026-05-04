using ECommerce.Data.Models;
using ECommerce.Data.Models.DTO;

namespace ECommerce.Services.Interface
{
    public interface IXeroService
    {
        Task<string> CreateInvoice(Transaction transaction, string email);
        Task SaveIntegrationAsync(string code, int accountId);
        Task<string> CreateInvoiceAndMarkAsPaid(Transaction transaction, string email, decimal amount, string reference);

        Task<string> CreateOrGetContactAsync(string name, string email, string phoneNumber);
        Task<List<XeroContactDto>> GetCustomersAsync();
        Task<XeroContactDto> GetCustomerByEmailAsync(string email);
        Task CancelInvoiceForFailedPaymentAsync(string invoiceId);
     
    }
}
