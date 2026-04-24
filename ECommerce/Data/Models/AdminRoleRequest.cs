using ECommerce.Data.Models.Enums;

namespace ECommerce.Data.Models
{
    public class AdminRoleRequest
    {
        public int Id { get; private set; }
        public int RequestedByUserId {  get; private set; }
        public User RequestedByUser {  get; private set; }
        public int? ReviewedByAdminId {  get; private set; }
        public User ReviewedByAdmin { get; private set; }
        public AdminRoleRequestStatus Status { get; private set; }
        public DateTime RequestedAt { get; private set; }
        public DateTime? ReviewedAt { get; private set; }
        public string? RejectionReason { get; private set; }

        protected AdminRoleRequest() { }

        public AdminRoleRequest(int requestedByUserId)
        {
            RequestedByUserId = requestedByUserId;
            Status = AdminRoleRequestStatus.Pending;
            RequestedAt = DateTime.UtcNow;
        }

        public void Approve(int adminId)
        {
            Status = AdminRoleRequestStatus.Approved;
            ReviewedByAdminId = adminId;
            ReviewedAt = DateTime.UtcNow;
        }

        public void Reject(int adminId, string reason)
        {
            Status = AdminRoleRequestStatus.Rejected;
            ReviewedByAdminId = adminId;
            ReviewedAt = DateTime.UtcNow;
            RejectionReason = reason;
        }

    }
}
