using ECommerce.Data.Models.DTO;
using ECommerce.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Security.Cryptography;
using System.Text;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/xero")]
    public class XeroController : ControllerBase
    {
        private readonly IXeroService _xeroService;
        private readonly IConfiguration _config;
        private readonly IPaymentSyncService _paymentSyncService;
        private readonly ILogger<XeroController> _logger;

        public XeroController(
            IXeroService xeroService,
            IConfiguration config,
            IPaymentSyncService paymentSyncService,
            ILogger<XeroController> logger)
        {
            _xeroService = xeroService;
            _config = config;
            _paymentSyncService = paymentSyncService;
            _logger = logger;
        }

        
        [HttpGet("connect/{accountId}")]
        public IActionResult Connect(int accountId)
        {
            var clientId = _config["Xero:ClientId"];
            var redirectUri = _config["Xero:RedirectUri"];

            if (string.IsNullOrWhiteSpace(clientId))
                return BadRequest("Xero ClientId is missing");

            if (string.IsNullOrWhiteSpace(redirectUri))
                return BadRequest("Xero RedirectUri is missing");

            var scopes = string.Join(" ", new[]
            {
                "openid",
                "profile",
                "email",
                "offline_access",
                "accounting.invoices",
                "accounting.contacts"
            });

            var url = "https://login.xero.com/identity/connect/authorize" +
                      "?response_type=code" +
                      $"&client_id={Uri.EscapeDataString(clientId)}" +
                      $"&redirect_uri={Uri.EscapeDataString(redirectUri)}" +
                      $"&scope={Uri.EscapeDataString(scopes)}" +
                      $"&state={accountId}";

            return Redirect(url);
        }

        
        [AllowAnonymous]
        [HttpGet("callback")]
        public async Task<IActionResult> Callback(
            [FromQuery] string code,
            [FromQuery] string state)
        {
            if (string.IsNullOrWhiteSpace(code))
                return BadRequest("Code not found");

            if (!int.TryParse(state, out int accountId))
                return BadRequest("Invalid accountId");

            await _xeroService.SaveIntegrationAsync(code, accountId);

            return Ok("Xero connected successfully");
        }

       
        [HttpGet("customers")]
        public async Task<IActionResult> GetCustomers()
        {
            var customers = await _xeroService.GetCustomersAsync();
            return Ok(customers);
        }

        
        [HttpGet("customers/by-email")]
        public async Task<IActionResult> GetCustomerByEmail([FromQuery] string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return BadRequest("Email is required");

            var customer = await _xeroService.GetCustomerByEmailAsync(email);

            if (customer == null)
                return NotFound("Customer not found in Xero");

            return Ok(customer);
        }

       
        [AllowAnonymous]
        [HttpPost("webhooks")]
        public async Task<IActionResult> XeroWebhook()
        {
            using var reader = new StreamReader(Request.Body, Encoding.UTF8);
            var rawBody = await reader.ReadToEndAsync();

            var webhookKey = _config["Xero:WebhookKey"];

            if (string.IsNullOrWhiteSpace(webhookKey))
                return StatusCode(500, "Webhook key not configured");

            if (!Request.Headers.TryGetValue("x-xero-signature", out var signature))
                return Unauthorized("Missing signature header");

            if (!IsValidXeroSignature(rawBody, signature!, webhookKey))
            {
                _logger.LogWarning("Invalid Xero webhook signature");
                return Unauthorized("Invalid signature");
            }

            XeroWebhookPayload? payload;

            try
            {
                payload = JsonConvert.DeserializeObject<XeroWebhookPayload>(rawBody);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Invalid webhook payload");
                return BadRequest("Invalid payload");
            }

            if (payload?.events == null || !payload.events.Any())
                return Ok();

            foreach (var evt in payload.events)
            {
                if (evt.eventCategory != "INVOICE" || evt.eventType != "UPDATE")
                    continue;

                if (string.IsNullOrWhiteSpace(evt.resourceId) ||
                    string.IsNullOrWhiteSpace(evt.tenantId))
                    continue;

                try
                {
                    await _paymentSyncService.XeroPaymentAsync(
                        evt.resourceId,
                        evt.tenantId
                    );
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to process webhook for {InvoiceId}", evt.resourceId);
                }
            }

            return Ok();
        }
       private static bool IsValidXeroSignature(
            string payload,
            string signature,
            string webhookKey)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(webhookKey));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
            var computed = Convert.ToBase64String(hash);

            return computed == signature;
        }
    }
}