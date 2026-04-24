namespace ECommerce.Data.Models.DTO
{
    public class AdminRoleEmailDto
    {
        public string ToEmail { get; set; }
        public string CustomerName { get; set; }
        public bool IsApproved { get; set; }
        public string? RejectionReason { get; set; }
    }
}
