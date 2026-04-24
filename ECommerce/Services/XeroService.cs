using ECommerce.Data.Models;
using ECommerce.Data.Models.DTO;
using ECommerce.Repository.Interfaces;
using ECommerce.Services.Interface;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace ECommerce.Services
{
    public class XeroService : IXeroService
    {
        private readonly IConfiguration _config;
        private readonly HttpClient _http;
        private readonly IunitOfWork _unit;
        private readonly ILogger<XeroService> _logger;

        public XeroService(IConfiguration config, HttpClient http, IunitOfWork unit, ILogger<XeroService> logger)
        {
            _config = config;
            _http = http;
            _unit = unit;
            _logger = logger;
        }

        public async Task SaveIntegrationAsync(string code, int accountId)
        {
            var token = await ExchangeCodeForTokenAsync(code);
            var tenantId = await GetTenantIdAsync(token.accesstoken);

            var existing = await _unit.XeroIntegrations.GetByAccountIdAsync(accountId);

            if (existing == null)
            {
                var xeroAccount = new XeroAccount(
                    accountId,
                    tenantId,
                    token.accesstoken,
                    token.refreshtoken,
                    DateTime.UtcNow.AddSeconds(token.expires_in - 60)
                );

                await _unit.XeroIntegrations.AddAsync(xeroAccount);
            }
            else
            {
                existing.UpdateTenant(tenantId);
                existing.UpdateToken(
                    token.accesstoken,
                    token.refreshtoken,
                    DateTime.UtcNow.AddSeconds(token.expires_in - 60)
                );

                _unit.XeroIntegrations.Update(existing);
            }

            await _unit.SaveChangesAsync();
        }

        public async Task<string> CreateInvoice(Transaction transaction, string email)
        {
            var connection = await GetValidConnectionAsync();
            SetHeaders(connection.AccessToken, connection.TenantId);

            var payload = new
            {
                Invoices = new[]
                {
            new
            {
                Type = "ACCREC",
                Contact = new
                {
                    Name = email,
                    EmailAddress = email
                },
                LineItems = transaction.Items.Select(i => new
                {
                    Description = $"Product {i.ProductId}",
                    Quantity = i.Quantity,
                    UnitAmount = i.Price,
                    AccountCode = "200",
                    TaxType = "NONE"
                }),
                Date = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                DueDate = DateTime.UtcNow.AddDays(30).ToString("yyyy-MM-dd"),
                Status = "AUTHORISED",
                CurrencyCode = "INR",       
                SentToContact = true    
            }
        }
            };

            var response = await _http.PostAsync(
                "https://api.xero.com/api.xro/2.0/Invoices",
                new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json")
            );

            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(result);

            dynamic json = JsonConvert.DeserializeObject(result)!;

            var invoice = json.Invoices[0];
            if (invoice.HasErrors == true)
            {
                var errors = ((IEnumerable<dynamic>)invoice.ValidationErrors)
                    .Select(e => (string)e.Message);
                throw new Exception($"Xero validation failed: {string.Join(", ", errors)}");
            }

            return (string)invoice.InvoiceID;  // ← clean return
        }



        private async Task<XeroTokenResponse> ExchangeCodeForTokenAsync(string code)
        {
            var clientId = _config["Xero:ClientId"];
            var clientSecret = _config["Xero:ClientSecret"];
            var redirectUri = _config["Xero:RedirectUri"];

            if (string.IsNullOrWhiteSpace(clientId) ||
                string.IsNullOrWhiteSpace(clientSecret) ||
                string.IsNullOrWhiteSpace(redirectUri))
            {
                throw new Exception("Xero configuration is missing in appsettings.json");
            }

            var basicToken = Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}")
            );

            _http.DefaultRequestHeaders.Clear();
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", basicToken);

            var formData = new Dictionary<string, string>
            {
                { "grant_type", "authorization_code" },
                { "code", code },
                { "redirect_uri", redirectUri }
            };

            var response = await _http.PostAsync(
                "https://identity.xero.com/connect/token",
                new FormUrlEncodedContent(formData)
            );

            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(result);

            var token = JsonConvert.DeserializeObject<XeroTokenResponse>(result);
            if (token == null)
                throw new Exception("Invalid token response from Xero");

            return token;
        }

        private async Task<string> GetTenantIdAsync(string accessToken)
        {
            _http.DefaultRequestHeaders.Clear();
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _http.GetAsync("https://api.xero.com/connections");
            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(result);

            var tenants = JsonConvert.DeserializeObject<List<XeroTenantResponse>>(result);
            var tenant = tenants?.FirstOrDefault();

            if (tenant == null)
                throw new Exception("No tenant found for this Xero connection");

            return tenant.tenantId;
        }

        private async Task<XeroAccount> GetValidConnectionAsync()
        {
            var connection = await _unit.XeroIntegrations.GetActiveAsync();

            if (connection == null)
                throw new Exception("Xero connection not found");

            if (connection.AccessTokenExpiry <= DateTime.UtcNow)
            {
                await RefreshAccessTokenAsync(connection);
            }

            return connection;
        }

        private async Task RefreshAccessTokenAsync(XeroAccount connection)
        {
            var clientId = _config["Xero:ClientId"];
            var clientSecret = _config["Xero:ClientSecret"];

            if (string.IsNullOrWhiteSpace(clientId) ||
                string.IsNullOrWhiteSpace(clientSecret))
            {
                throw new Exception("Xero configuration is missing in appsettings.json");
            }

            var basicToken = Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}")
            );

            _http.DefaultRequestHeaders.Clear();
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Basic", basicToken);

            var formData = new Dictionary<string, string>
            {
                { "grant_type", "refresh_token" },
                { "refresh_token", connection.RefreshToken }
            };

            var response = await _http.PostAsync(
                "https://identity.xero.com/connect/token",
                new FormUrlEncodedContent(formData)
            );

            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception(result);

            var token = JsonConvert.DeserializeObject<XeroTokenResponse>(result);
            if (token == null)
                throw new Exception("Invalid refresh token response from Xero");

            connection.UpdateToken(
                token.accesstoken,
                token.refreshtoken,
                DateTime.UtcNow.AddSeconds(token.expires_in - 60)
            );

            _unit.XeroIntegrations.Update(connection);
            await _unit.SaveChangesAsync();
        }

        public async Task MarkInvoiceAsPaid(string invoiceId, decimal amount,  string reference)
        {
            var connection = await GetValidConnectionAsync();
            SetHeaders(connection.AccessToken, connection.TenantId);

            var payload = new
            {
                Payments = new[]
                {
            new
            {
                Invoice = new
                {
                    InvoiceID = invoiceId
                },
                Account = new
                {
                    Code = "459" // 👈 your bank account
                },
                Date = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                Amount = amount,
                Reference = reference
            }
        }
            };

            var response = await _http.PostAsync(
                "https://api.xero.com/api.xro/2.0/Payments",
                new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json")
            );

            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Xero Payment Failed: {result}");
        }
        private void SetHeaders(string accessToken, string tenantId)
        {
            _http.DefaultRequestHeaders.Clear();
            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);

            _http.DefaultRequestHeaders.Add("Xero-tenant-id", tenantId);
        }
    }
}