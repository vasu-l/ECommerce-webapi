using ECommerce.Data.Models;
using ECommerce.Data.Models.Enums;

namespace ECommerce.Repository.Interfaces
{
    public interface IUserAccountRepository
    {
        Task<UserAccount> GetUserAccountAsync(int  userId, int accountId);
        Task AddUserToAccountAsync(UserAccount userAccount);
        Task UpdateRoleAsync(UserAccount userAccount);
        Task RemoveUserAsync(UserAccount userAccount);
        Task AddAsync(UserAccount userAccount);
    }
}
