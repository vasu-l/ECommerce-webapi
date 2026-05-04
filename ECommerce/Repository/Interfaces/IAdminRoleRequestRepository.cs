using ECommerce.Data.Models;

namespace ECommerce.Repository.Interfaces
{
    public interface IAdminRoleRequestRepository : ICrudBaseRepository<AdminRoleRequest>
    {
          
        Task<List<AdminRoleRequest>> GetPendingAsync();
        Task<bool> HasPendingRequestAsync(int userId);
    }
}
