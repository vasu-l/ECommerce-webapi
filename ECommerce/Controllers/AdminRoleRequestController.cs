using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using ECommerce.Services.Interface;
using System.Security.Claims;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/adminrolerequest")]
    public class AdminRoleRequestController : ControllerBase
    {
        private readonly IAdminRoleRequestservice _service;

        public AdminRoleRequestController(IAdminRoleRequestservice service)
        {
            _service = service;
        }

        [HttpPost("submit")]
        [Authorize]
        public async Task<IActionResult> Submit()
        {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            await _service.SubmitRequestAsync(userId);
            return Ok(new { message = "Request submitted successfully." });
        }

        [HttpGet("pending")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetPending()
        {
            var requests = await _service.GetPendingRequestsAsync();
            return Ok(requests);
        }

        [HttpPost("approve/{requestId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Approve(int requestId)
        {
            var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            await _service.ApproveAsync(requestId, adminId);
            return Ok(new { message = "Request approved successfully." });
        }

        [HttpPost("reject/{requestId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Reject(int requestId, [FromBody] string reason)
        {
            var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
            await _service.RejectAsync(requestId, adminId, reason);
            return Ok(new { message = "Request rejected successfully." });

        }
    }
}

