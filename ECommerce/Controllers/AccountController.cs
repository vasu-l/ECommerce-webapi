using ECommerce.Data.Models.Enums;
using ECommerce.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/account")]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;

        public AccountController(IAccountService accountService)
        {
            _accountService = accountService;
        }

        [HttpPost("add-user")]
        public async Task<IActionResult> AddUser(int ownerId, int accountId, int userId, AccountRole role)
        {
            await _accountService.AddUserToAccount(ownerId, userId, accountId, role);

            return Ok("User added");
        }

        [HttpPut("change-role")]
        public async Task<IActionResult> ChangeRole(int ownerId, int userId, int accountId, AccountRole role)
        {
            await _accountService.ChangeUserRole(ownerId, userId, accountId, role);

            return Ok("Role updated");
        }

        [HttpDelete("remove-user")]
        public async Task<IActionResult> RemoveUser(int ownerId, int userId, int accountId)
        {
            await _accountService.RemoveUser(ownerId, userId, accountId);

            return Ok("User removed");
        }

        [HttpPut("transfer-ownership")]
        public async Task<IActionResult> TransferOwnership(int currentOwnerId, int newOwnerId, int accountId)
        {
            await _accountService.TransferOwnership(currentOwnerId, newOwnerId, accountId);
            return Ok("Ownership transferred successfully");
        }
    }

}

