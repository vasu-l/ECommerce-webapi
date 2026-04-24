using ECommerce.Services.Interface;
using ECommerce.Data.Models.DTO;
using ECommerce.Repository.Interfaces;
using ECommerce.Data.Models;
using ECommerce.Data.Models.Enums;

namespace ECommerce.Services
{
    public class AdminRoleRequestService : IAdminRoleRequestservice
    {
        private readonly IunitOfWork _unit;
        private readonly IEmailService _service;

        public AdminRoleRequestService(IunitOfWork unit, IEmailService service)
        {
            _unit = unit;
            _service = service;
        }

        public async Task SubmitRequestAsync(int userId)
        {
            var user = await _unit.Users.GetByIdAsync(userId)
                ?? throw new Exception("User not found.");

            if (user.Role == PlatformRole.Admin)
                throw new Exception("You are already a Platform Admin.");

            bool hasPending = await _unit.AdminRoleRequests.HasPendingRequestAsync(userId);
            if (hasPending)
                throw new Exception("You already have a pending request.");

            var request = new AdminRoleRequest(userId);
            await _unit.AdminRoleRequests.AddAsync(request);
            await _unit.SaveChangesAsync();
        }

        public async Task ApproveAsync(int requestId, int adminId)
        {
            var request = await _unit.AdminRoleRequests.GetByIdAsync(requestId)
                ?? throw new KeyNotFoundException("Request not found.");

            if (request.Status != AdminRoleRequestStatus.Pending)
                throw new InvalidOperationException("Only pending requests can be approved.");

            // upgrade user role
            request.RequestedByUser.MakeAdmin();
            request.Approve(adminId);

            await _unit.SaveChangesAsync();

            // send approval email
            await _service.SendAdminRoleEmailAsync(new AdminRoleEmailDto
            {
                ToEmail = request.RequestedByUser.Email,
                CustomerName = request.RequestedByUser.AccountName,
                IsApproved = true
            });
        }

        public async Task RejectAsync(int requestId, int adminId, string reason)
        {
            var request = await _unit.AdminRoleRequests.GetByIdAsync(requestId)
                ?? throw new KeyNotFoundException("Request not found.");

            if (request.Status != AdminRoleRequestStatus.Pending)
                throw new InvalidOperationException("Only pending requests can be rejected.");

            request.Reject(adminId, reason);
            await _unit.SaveChangesAsync();

            // send rejection email
            await _service.SendAdminRoleEmailAsync(new AdminRoleEmailDto
            {
                ToEmail = request.RequestedByUser.Email,
                CustomerName = request.RequestedByUser.AccountName,
                IsApproved = false,
                RejectionReason = reason
            });
        }

        public async Task<List<AdminRoleRequest>> GetPendingRequestsAsync()
        {
            return await _unit.AdminRoleRequests.GetPendingAsync();
        }
    }
}
