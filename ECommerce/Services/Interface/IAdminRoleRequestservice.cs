using ECommerce.Data.Models;

namespace ECommerce.Services.Interface
{
    public interface IAdminRoleRequestservice
    {
        Task SubmitRequestAsync(int userId);
        Task ApproveAsync(int requestId, int adminId);
        Task RejectAsync(int requestId, int adminId, string reason);
        Task<List<AdminRoleRequest>> GetPendingRequestsAsync();
    }
}
