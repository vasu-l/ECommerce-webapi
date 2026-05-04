using ECommerce.Constants;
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
        private readonly XeroHttpClient _xeroHttpClient;

        public XeroService(IConfiguration config, HttpClient http, IunitOfWork unit, ILogger<XeroService> logger, XeroHttpClient xeroHttpClient)
        {
            _config = config;
            _http = http;
            _unit = unit;
            _logger = logger;
            _xeroHttpClient = xeroHttpClient;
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
                    DateTime.UtcNow.AddSeconds(token.expires_in - XeroConstants.TokenExpiryBufferSeconds)
                );

                await _unit.XeroIntegrations.AddAsync(xeroAccount);
                return;
            }

            existing.UpdateTenant(tenantId);
            existing.UpdateToken(
                token.accesstoken,
                token.refreshtoken,
                DateTime.UtcNow.AddSeconds(token.expires_in - XeroConstants.TokenExpiryBufferSeconds)
            );

            _unit.XeroIntegrations.Update(existing);
        }

        public async Task<List<XeroContactDto>> GetCustomersAsync()
        {
            var result = await _xeroHttpClient.GetContactsAsync(
                XeroConstants.ContactsEndpoint
            );

            var response = JsonConvert.DeserializeObject<XeroContactsResponse>(result);

            return response?.Contacts ?? new List<XeroContactDto>();
        }

        public async Task<XeroContactDto?> GetCustomerByEmailAsync(string email)
        {
            var customers = await GetCustomersAsync();

            return customers.FirstOrDefault(x =>
                !string.IsNullOrWhiteSpace(x.EmailAddress) &&
                x.EmailAddress.Equals(email, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<string> CreateOrGetContactAsync(
            string name,
            string email,
            string phoneNumber)
        {
            var existingCustomer = await GetCustomerByEmailAsync(email);

            if (existingCustomer != null)
            {
                return existingCustomer.ContactID;
            }

            var payload = new
            {
                Contacts = new[]
                {
                    new
                    {
                        Name = name,
                        EmailAddress = email,
                        Phones = new[]
                        {
                            new
                            {
                                PhoneType = XeroConstants.PhoneTypeMobile,
                                PhoneNumber = phoneNumber
                            }
                        }
                    }
                }
            };

            var result = await _xeroHttpClient.PostCreateContactandInvoiceAsync(
                XeroConstants.ContactsEndpoint, payload
            );

            var response = JsonConvert.DeserializeObject<XeroContactsResponse>(result);

            if (response?.Contacts == null || !response.Contacts.Any())
            {
                throw new Exception(XeroConstants.InvalidContactResponseMessage);
            }

            return response.Contacts.First().ContactID;
        }

        public async Task<string> CreateInvoice(Transaction transaction, string email)
        {
            var contactId = await CreateOrGetContactAsync(
                email,
                email,
                XeroConstants.DefaultPhoneNumber
            );

            var payload = BuildInvoicePayload(
                transaction,
                contactId,
                XeroConstants.InvoiceStatusAuthorized
            );

            var result = await _xeroHttpClient.PostCreateContactandInvoiceAsync(
                XeroConstants.InvoicesEndpoint,
                payload
            );

            var response = JsonConvert.DeserializeObject<XeroInvoicesResponse>(result);
            var invoice = response?.Invoices?.FirstOrDefault();

            ValidateInvoiceResponse(invoice);

            return invoice!.InvoiceID;
        }

        public async Task<string> CreateInvoiceAndMarkAsPaid(
            Transaction transaction,
            string email,
            decimal amount,
            string reference)
        {
            var invoiceId = await CreateInvoice(transaction, email);

            await MarkInvoiceAsPaidAsync(invoiceId, amount, reference);

            return invoiceId;
        }

        public async Task CancelInvoiceForFailedPaymentAsync(string invoiceId)
        {
            var payload = new
            {
                Invoices = new[]
                {
                    new
                    {
                        InvoiceID = invoiceId,
                        Status = XeroConstants.InvoiceStatusVoided
                    }
                }
            };

            await _xeroHttpClient.PostCreateContactandInvoiceAsync(
                
                XeroConstants.InvoicesEndpoint,
                payload
            );
        }

        private async Task MarkInvoiceAsPaidAsync(string invoiceId, decimal amount, string reference)
        {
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
                            Code = XeroConstants.BankAccountCode
                        },
                        Date = DateTime.UtcNow.ToString(XeroConstants.DateFormat),
                        Amount = amount,
                        Reference = reference
                    }
                }
            };

            await _xeroHttpClient.PostCreateContactandInvoiceAsync(
                
                XeroConstants.InvoicesEndpoint,
                payload
            );
        }

       


        private async Task<XeroTokenResponse> ExchangeCodeForTokenAsync(string code)
        {
            var clientId = GetRequiredConfig(XeroConstants.ClientIdKey);
            var clientSecret = GetRequiredConfig(XeroConstants.ClientSecretKey);
            var redirectUri = GetRequiredConfig(XeroConstants.RedirectUriKey);

            SetBasicAuthHeader(clientId, clientSecret);

            var formData = new Dictionary<string, string>
            {
                { XeroConstants.GrantTypeKey, XeroConstants.AuthorizationCodeGrantType },
                { XeroConstants.CodeKey, code },
                { XeroConstants.RedirectUriFormKey, redirectUri }
            };

            var response = await _http.PostAsync(
                XeroConstants.IdentityTokenUrl,
                new FormUrlEncodedContent(formData)
            );

            var result = await _xeroHttpClient.PostFormAccessTokenAsync(
                XeroConstants.IdentityTokenUrl,
                formData);

            var token = JsonConvert.DeserializeObject<XeroTokenResponse>(result);

            if (token == null)
            {
                throw new Exception(XeroConstants.InvalidTokenResponseMessage);
            }

            return token;
        }

        private async Task<string> GetTenantIdAsync(string accessToken)
        {
            _http.DefaultRequestHeaders.Clear();

            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(XeroConstants.BearerScheme, accessToken);

            var response = await _http.GetAsync(XeroConstants.ConnectionsUrl);

            var result = await _xeroHttpClient.GetContactsAsync(XeroConstants.ConnectionsUrl);

            var tenants = JsonConvert.DeserializeObject<List<XeroTenantResponse>>(result);
            var tenant = tenants?.FirstOrDefault();

            if (tenant == null)
            {
                throw new Exception(XeroConstants.NoTenantFoundMessage);
            }

            return tenant.tenantId;
        }

        private async Task<XeroAccount> GetValidConnectionAsync()
        {
            var connection = await _unit.XeroIntegrations.GetActiveAsync();

            if (connection == null)
            {
                throw new Exception(XeroConstants.ConnectionNotFoundMessage);
            }

            if (connection.AccessTokenExpiry <= DateTime.UtcNow)
            {
                await RefreshAccessTokenAsync(connection);
            }

            return connection;
        }

        private async Task RefreshAccessTokenAsync(XeroAccount connection)
        {
            var clientId = GetRequiredConfig(XeroConstants.ClientIdKey);
            var clientSecret = GetRequiredConfig(XeroConstants.ClientSecretKey);

            SetBasicAuthHeader(clientId, clientSecret);

            var formData = new Dictionary<string, string>
            {
                { XeroConstants.GrantTypeKey, XeroConstants.RefreshTokenGrantType },
                { XeroConstants.RefreshTokenKey, connection.RefreshToken }
            };

            var response = await _http.PostAsync(
                XeroConstants.IdentityTokenUrl,
                new FormUrlEncodedContent(formData)
            );

            var result = await _xeroHttpClient.PostFormAccessTokenAsync(XeroConstants.IdentityTokenUrl, formData);

            var token = JsonConvert.DeserializeObject<XeroTokenResponse>(result);

            if (token == null)
            {
                throw new Exception(XeroConstants.InvalidRefreshTokenResponseMessage);
            }

            connection.UpdateToken(
                token.accesstoken,
                token.refreshtoken,
                DateTime.UtcNow.AddSeconds(token.expires_in - XeroConstants.TokenExpiryBufferSeconds)
            );

            _unit.XeroIntegrations.Update(connection);
        }

        private object BuildInvoicePayload(Transaction transaction, string contactId, string status)
        {
            return new
            {
                Invoices = new[]
                {
                    new
                    {
                        Type = XeroConstants.InvoiceType,
                        Contact = new
                        {
                            ContactID = contactId
                        },
                        LineItems = transaction.Items.Select(item => new
                        {
                            Description = string.Format(
                                XeroConstants.ProductDescriptionFormat,
                                item.ProductId
                            ),
                            Quantity = item.Quantity,
                            UnitAmount = item.Price,
                            AccountCode = XeroConstants.SalesAccountCode,
                            TaxType = XeroConstants.TaxType
                        }),
                        Date = DateTime.UtcNow.ToString(XeroConstants.DateFormat),
                       
                        Status = status,
                        CurrencyCode = XeroConstants.Currency,
                        SentToContact = XeroConstants.SentToContact
                    }
                }
            };
        }

       
        private void ValidateInvoiceResponse(XeroInvoiceDto? invoice)
        {
            if (invoice == null)
            {
                throw new Exception(XeroConstants.InvalidInvoiceResponseMessage);
            }

            if (invoice.HasErrors)
            {
                var errors = invoice.ValidationErrors.Select(x => x.Message);

                throw new Exception(
                    string.Format(
                        XeroConstants.InvoiceValidationFailedMessage,
                        string.Join(XeroConstants.ErrorSeparator, errors)
                    )
                );
            }
        }

        private string GetRequiredConfig(string key)
        {
            var value = _config[key];

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new Exception(
                    string.Format(XeroConstants.ConfigMissingMessage, key)
                );
            }

            return value;
        }

        private void SetBasicAuthHeader(string clientId, string clientSecret)
        {
            var basicToken = Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}")
            );

            _http.DefaultRequestHeaders.Clear();

            _http.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(XeroConstants.BasicScheme, basicToken);
        }

       
    }
}