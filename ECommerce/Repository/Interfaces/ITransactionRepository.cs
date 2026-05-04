using ECommerce.Data.Models;
using ECommerce.Data.Models.DTO;

namespace ECommerce.Repository.Interfaces
{
    public interface ITransactionRepository : ICrudBaseRepository<Transaction>
    {
        
        Task<List<Transaction>> GetByAccountAsync(int accountId);
        Task<List<Transaction>> GetFilteredAsync(TransactionFilterDto filter);
        Task AddItemAsync(TransactionItem item);
        
    }
}
