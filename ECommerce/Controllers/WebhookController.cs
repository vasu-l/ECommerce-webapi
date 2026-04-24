using ECommerce.Services.Interface;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using ECommerce.Data.Models;
using Microsoft.AspNetCore.Authorization;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using ECommerce.Data.Models.DTO;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/webhook")]
    public class WebhookController : ControllerBase
    {
        private readonly IPaymentSyncService _service;
        private readonly IConfiguration _config;
        private readonly ILogger<WebhookController> _logger;

        public WebhookController(IPaymentSyncService service, IConfiguration config, ILogger<WebhookController> logger)
        {
            _service = service;
            _config = config;
            _logger = logger;
        }

        [AllowAnonymous]
        [HttpPost("razorpay")]
        public async Task<IActionResult> HandleWebhook()
        {
            using var reader = new StreamReader(Request.Body, Encoding.UTF8);
            var body = await reader.ReadToEndAsync();

            var webhookSecret = _config["Razorpay:WebhookSecret"];
            if (string.IsNullOrEmpty(webhookSecret))
                return StatusCode(500, "Razorpay webhook secret not configured");

            if (!Request.Headers.TryGetValue("X-Razorpay-Signature", out var signature))
                return Unauthorized("Missing signature header");

            if(!IsValidSignature(body, signature!, webhookSecret))
            {
                _logger.LogWarning("Invalid Razorpay webhook signature received");

                return Unauthorized("Invalid Signature");

            }

            RazorpayWebhookPayload? payload;
            try
            {
                payload = JsonConvert.DeserializeObject<RazorpayWebhookPayload>(body);
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to parese Razorpay webhook payload");

                return BadRequest("Invalid Payload");
            }

            if (payload == null)
                return BadRequest("Empty Payload");

            if(payload.@event != "payment.captured")
            {
                _logger.LogInformation("Ignoring Razorpay event: {Event}", payload.@event);

                return Ok(); 
            }

            var payment = payload.payload?.payment?.entity;

            if (payment == null)
                return BadRequest("Missing payment entity");

            if(payment.notes == null || !payment.notes.TryGetValue("account_id", out var accountIdStr) || !int.TryParse(accountIdStr, out var accountId))
            {
                _logger.LogWarning("account_id missing in Razorpay payment notes for payment{Id}", payment.id);

                return BadRequest("account_id missing in payment notes");
            }

            var amountInRupees = payment.amount / 100m; // paise → rupees

            try
            {
                await _service.PaypalPaymentAsync(
                    PayPalPaymentId: payment.id!,
                    OrderId: payment.order_id!,
                    amount: amountInRupees,
                    email: payment.email ?? "unknown@email.com",
                    accountId: accountId
                );
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Error handling Razorpay payment {Id}", payment.id);
                
                return StatusCode(500, "Sync failed — will retry");
            }

            return Ok();
        }

        private static bool IsValidSignature(string payload, string signature, string secret)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
            var computed = BitConverter.ToString(hash).Replace("-", "").ToLower();
            return computed == signature.ToLower();
        }
    }
}

            


    
