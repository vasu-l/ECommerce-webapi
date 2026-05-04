using ECommerce.Data.Models.Enums;

namespace ECommerce.Services.Interface
{
    public interface IAccountService
    {
        Task AddUserToAccount(int ownerId, int userId, int accountId, AccountRole role);
        Task ChangeUserRole(int ownerId, int userId, int accountId, AccountRole newRole);
        Task TransferOwnership(int ownerId, int userId, int accountId);
        Task RemoveUser(int ownerId, int userId, int accountId);
        Task<AccountRole> GetUserRoleAsync(int userId, int accountId);
    }
}

