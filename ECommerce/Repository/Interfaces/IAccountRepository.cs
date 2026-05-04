using ECommerce.Data.Models;

namespace ECommerce.Repository.Interfaces
{
    public interface IAccountRepository : ICrudBaseRepository<Account>
    {
        Task<Account> GetByIdAsync(int accountId);
        Task<List<Account>> GetAllAsync();
        Task AddAsync(Account account);
        Task Update(Account account);
        Task<Account> GetByUserIdAsync(int userId);
    }
}
