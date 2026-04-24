using ECommerce.Data.Models;
using ECommerce.Data.Models.DTO;

namespace ECommerce.Repository.Interfaces
{
    public interface ITransactionRepository
    {
        Task<Transaction?> GetByIdAsync(int id);
        Task<List<Transaction>> GetByAccountAsync(int accountId);
       
        Task<List<Transaction>> GetAllAsync();
        Task AddAsync(Transaction transaction);
        Task UpdateAsync(Transaction transaction);
        Task<List<Transaction>> GetFilteredAsync(TransactionFilterDto filter);
        Task AddItemAsync(TransactionItem item);
        
    }
}
