using ECommerce.Data.Models;
using ECommerce.Data.Models.DTO;

namespace ECommerce.Services.Interface
{
    public interface ITransactionService
    {
        Task Confirm(int transactionId);
        Task Process(int transactionId);
        Task Ship(int transactionId);
        Task Deliver(int transactionId);
        Task Cancel(int transactionId);
        Task Refund(int transactionId);
        Task<List<Transaction>> GetTransactions(TransactionFilterDto filter);
        Task ProcessCashPayment(int transactionId);
        Task<int> CreateAsync(int accountId, int userId, int addressId);

    }
}
