using ECommerce.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/payment")]
    [Authorize]
    public class PaymentController : ControllerBase
    {
        private readonly IPayPalService _paypalService;

        public PaymentController(IPayPalService paypalService)
        {
            _paypalService = paypalService;
        }

        [HttpPost("create-order")]
        public async Task<IActionResult> CreateOrder()
        {
            var accountId = int.Parse(User.FindFirst("accountId")!.Value);
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _paypalService.CreateOrder(accountId,userId);
            return Ok(new { 
                orderId = result.OrderId,
                approvalUrl = result.ApprovalUrl
            });
        }

        [HttpPost("start-checkout")]
        public async Task<IActionResult> StartCheckout()
        {
            var accountId = int.Parse(User.FindFirst("accountId")!.Value);
          
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var result = await _paypalService.CreateOrder(accountId, userId);

            return Redirect(result.ApprovalUrl);
        }

        // ← PayPal redirects here automatically after user approves payment
        [HttpGet("success")]
        [AllowAnonymous]
        public async Task<IActionResult> Success([FromQuery] string token)
        {
            // token = orderId sent by PayPal automatically
            await _paypalService.ConfirmPayment(token);
            return Ok("Payment successful!");
        }

        [HttpGet("cancel")]
        [AllowAnonymous]
        public async Task<IActionResult> Cancel()
        {
            return Ok("Payment cancelled.");
        }

        [HttpPost("retry")]
        public async Task<IActionResult> Retry([FromQuery] string orderId)
        {
            await _paypalService.RetryPayment(orderId);
            return Ok("Retry successful");
            
        }

        

    }

   
}
