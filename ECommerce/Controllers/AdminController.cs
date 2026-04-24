using ECommerce.Data.Models.DTO;
using ECommerce.Repository.Interfaces;
using ECommerce.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _service;
        private readonly IunitOfWork _unit;

        public AdminController(IAdminService service, IunitOfWork unit)
        {
            _service = service;
            _unit = unit;
        }

        [HttpGet("accounts")]
        public async Task<IActionResult> GetAccounts()
        {
            var result = await _service.GetAllAccounts();
            return Ok(result);
        }

        [HttpGet("users")]
        public async Task<IActionResult> GetUsers()
        {
            var result = await _service.GetAllUsers();
            return Ok(result);
        }

        [HttpGet("transactions")]
        public async Task<IActionResult> GetTransactions()
        {
            var result = await _service.GetAllTransactions();
            return Ok(result);
        }

        [HttpGet("transactions/filter")]
        public async Task<IActionResult> GetFiltered([FromQuery] TransactionFilterDto filter)
        {
            var result = await _unit.Transactions.GetFilteredAsync(filter);
            return Ok(result);
        }

        [HttpGet("transactions/export")]
        public async Task<IActionResult> Export()
        {
            var file = await _service.ExportTransactions();

            return File(file,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "transactions.xlsx");
        }

        [HttpDelete("users/{userId}")]
        public async Task<IActionResult> DeleteUser(int userId)
        {
            await _service.DeleteUserAsync(userId);
            return Ok(new { message = "User deleted successfully." });
        }
    }
}
