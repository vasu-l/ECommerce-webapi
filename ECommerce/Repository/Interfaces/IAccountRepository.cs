using ECommerce.Data.Models;

namespace ECommerce.Repository.Interfaces
{
    public interface IAccountRepository
    {
        Task<Account> GetByIdAsync(int accountId);
        Task<List<Account>> GetAllAsync();
        Task AddAsync(Account account);
        void Update(Account account);
        Task<Account> GetByUserIdAsync(int userId);
    }
}
