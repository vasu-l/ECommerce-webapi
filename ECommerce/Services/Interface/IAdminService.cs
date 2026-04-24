using ECommerce.Data.Models;

namespace ECommerce.Services.Interface
{
    public interface IAdminService
    {
       Task<List<Account>> GetAllAccounts();
       Task<List<User>> GetAllUsers();
       Task<List<Transaction>> GetAllTransactions();
       Task<byte[]> ExportTransactions();
       Task DeleteUserAsync(int userId);

    }
}
