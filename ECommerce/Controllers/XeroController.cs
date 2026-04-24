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
  
    public class XeroController : ControllerBase
    {
        private readonly IXeroService _xeroService;
        private readonly IConfiguration _config;
        private readonly IPaymentSyncService _service;
        private readonly ILogger<XeroController> _logger;

        public XeroController(IXeroService xeroService, IConfiguration config,IPaymentSyncService service, ILogger<XeroController> logger)
        {
            _xeroService = xeroService;
            _config = config;
            _service = service;
            _logger = logger;
        }

        [AllowAnonymous]
        [HttpGet("/callback")]
        public async Task<IActionResult> Callback([FromQuery] string code, [FromQuery] string state)
        {
            if (string.IsNullOrEmpty(code))
            {
                return BadRequest("Code not found");
            }

            if(!int.TryParse(state, out int accountId))
                return BadRequest("Invalid account Id");

            await _xeroService.SaveIntegrationAsync(code, accountId);

            return Ok("Xero connected successfully");

        }

        [AllowAnonymous]
        [HttpPost("/webhooks/xero")]
        public async Task<IActionResult> XeroWebhook()
        {
            using var reader = new StreamReader(Request.Body, Encoding.UTF8);

            var rawBody = await reader.ReadToEndAsync();

            var webhookkey = _config["Xero:WebhookKey"];

            if (string.IsNullOrEmpty(webhookkey))
                return StatusCode(500, "Xero webhook key not configured");

            if (!Request.Headers.TryGetValue("x-xero-signature", out var xeroSignature))
                return Unauthorized("Missing x-xero=signature header");

            if (!IsValidXeroSignature(rawBody, xeroSignature!, webhookkey))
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
                _logger.LogError(ex, "Failed to parse Xero webhook payload");
                return BadRequest("Invalid payload");
            }

            if (payload?.events == null || !payload.events.Any())
                return Ok(); 

            foreach (var xeroEvent in payload.events)
            {
                
                if (xeroEvent.eventCategory != "INVOICE" || xeroEvent.eventType != "UPDATE")
                    continue;

                if (string.IsNullOrWhiteSpace(xeroEvent.resourceId) ||
                    string.IsNullOrWhiteSpace(xeroEvent.tenantId))
                    continue;

                try
                {
                    await _service.XeroPaymentAsync(
                        xeroInvoiceId: xeroEvent.resourceId,
                        tenantId: xeroEvent.tenantId
                    );
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to handle Xero invoice update for {InvoiceId}", xeroEvent.resourceId);
                }
            }

            return Ok();
        }

        private static bool IsValidXeroSignature(string payload, string signature, string webhookKey)
        {
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(webhookKey));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
            var computed = Convert.ToBase64String(hash); 
            return computed == signature;
        }

        [HttpGet("/xero/connect/{accountId}")]
        public IActionResult Connect(int accountId)
        {
            

            var clientId = _config["Xero:ClientId"];
            var redirectUri = _config["Xero:RedirectUri"];

            if (string.IsNullOrWhiteSpace(clientId))
                return BadRequest("Xero ClientId is missing in appsettings");

            if (string.IsNullOrWhiteSpace(redirectUri))
                return BadRequest("Xero RedirectUri is missing in appsettings");

            var scopes = string.Join(" ", new[]
            {
                "openid",
                "profile",
                "email",
                "offline_access",
                "accounting.invoices"
            });

            var url = "https://login.xero.com/identity/connect/authorize" +
                      "?response_type=code" +
                      $"&client_id={Uri.EscapeDataString(clientId)}" +
                      $"&redirect_uri={Uri.EscapeDataString(redirectUri!)}" +
                      $"&scope={Uri.EscapeDataString(scopes)}" +
                      $"&state={accountId}";

            return Redirect(url);


        }
    }
}
 
       
