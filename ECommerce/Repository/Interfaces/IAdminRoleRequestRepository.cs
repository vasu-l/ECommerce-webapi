using ECommerce.Data.Models;

namespace ECommerce.Repository.Interfaces
{
    public interface IAdminRoleRequestRepository
    {
        Task AddAsync(AdminRoleRequest request);
        Task<AdminRoleRequest?> GetByIdAsync(int id);
        Task<List<AdminRoleRequest>> GetPendingAsync();
        Task<bool> HasPendingRequestAsync(int userId);
    }
}
