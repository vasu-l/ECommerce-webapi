using ECommerce.Data.Models;
using ECommerce.Data.Models.DTO;
using ECommerce.Repository.Interfaces;
using ECommerce.Services.Interface;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;


namespace ECommerce.Services
{
    public class PayPalService : IPayPalService
    {
        private readonly IunitOfWork _unit;
        private readonly IConfiguration _config;
        private readonly IEmailService _emailService;
        private readonly IXeroService _xeroService;
        private readonly HttpClient _http;
        private readonly ILogger<PayPalService> _logger;

        public PayPalService(IunitOfWork unit, IConfiguration config, IEmailService emailService, IXeroService xeroService, HttpClient http, ILogger<PayPalService> logger)
        {
            _unit = unit;
            _config = config;
            _emailService = emailService;
            _xeroService = xeroService;
            _http = http;
            _logger = logger;
        }

        private string GetBaseUrl() =>
           _config["PayPal:Mode"] == "live"
               ? "https://api-m.paypal.com"
               : "https://api-m.sandbox.paypal.com";

        private async Task<string> GetAccessTokenAsync()
        {
            var clientId = _config["PayPal:ClientId"];
            var clientSecret = _config["PayPal:ClientSecret"];

            var credentials = Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}"));

            var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{GetBaseUrl()}/v1/oauth2/token");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Basic", credentials);

            request.Content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("grant_type", "client_credentials")
            });

            var response = await _http.SendAsync(request);
            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"PayPal token error: {result}");

            dynamic json = JsonConvert.DeserializeObject(result)!;
            return (string)json.access_token;
        }

        // ─── Create Order ─────────────────────────────────────────────
        public async Task<PayPalOrderResponse> CreateOrder(int accountId, int userId)
        {
            var cartItems = await _unit.Carts.GetCartAsync(accountId);

            if (!cartItems.Any())
                throw new Exception("Cart is empty");

            decimal total = cartItems.Sum(x => x.Product.Price * x.Quantity);

            // ← Convert INR to USD (demo rate: 1 USD = 84 INR)
             decimal usdTotal = Math.Round(total / 84, 2);

            var accessToken = await GetAccessTokenAsync();

            var payload = new
            {
                intent = "CAPTURE",
                purchase_units = new[]
                {
                    new
                    {
                        amount = new
                        {
                            currency_code = "USD",
                            value = usdTotal.ToString("F2")
                           //value = total
                        },
                        reference_id = accountId.ToString(),
                        description = $"Order for account {accountId}"
                    }
                },
                /*payment_source = new
                {
                    card = new
                    {
                        attributes = new
                        {
                            verification = new
                            {
                                method = "SCA_ALWAYS"
                            }
                        }
                    }
                },*/
                application_context = new
                {
                    return_url = _config["PayPal:ReturnUrl"],
                    cancel_url = _config["PayPal:CancelUrl"],
                    brand_name = "ECommerce",
                    user_action = "PAY_NOW"
                }

            };


            var request = new HttpRequestMessage(HttpMethod.Post,
                 $"{GetBaseUrl()}/v2/checkout/orders");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", accessToken);
            
            request.Headers.Add("Prefer", "return=representation");

            request.Content = new StringContent(
                JsonConvert.SerializeObject(payload),
                Encoding.UTF8,
                "application/json");  

            var response = await _http.SendAsync(request);

            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
                throw new Exception($"PayPal order error: {result}");

            dynamic json = JsonConvert.DeserializeObject(result)!;

            string orderId = (string)json.id;
            string approvalUrl = ((IEnumerable<dynamic>)json.links)
                .First(l => (string)l.rel == "approve")
                .href;

            var payment = new ECommerce.Data.Models.Payment(
                accountId,
                userId,
                total,
                "PayPal",
                orderId
            );

            await _unit.Payments.AddAsync(payment);
            await _unit.SaveAsync();

            return new PayPalOrderResponse
            {
                OrderId = orderId,
                ApprovalUrl = approvalUrl
            };
        }

        // ─── Confirm Payment ──────────────────────────────────────────
        public async Task ConfirmPayment(string orderId)
        {
            var payment = await _unit.Payments.GetByPaypalOrderIdAsync(orderId);

            if (payment == null)
                throw new Exception("Payment not found");

            if (payment.Status == "Success")
                return;

           using var dbTransaction = await _unit.BeginTransactionAsync();

            try
            {
                // ← Capture PayPal order
                var accessToken = await GetAccessTokenAsync();

                var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    $"{GetBaseUrl()}/v2/checkout/orders/{orderId}/capture");

                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", accessToken);
                request.Content = new StringContent(
                    "{}", Encoding.UTF8, "application/json");

                var response = await _http.SendAsync(request);

                var result = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception($"PayPal capture error: {result}");

                dynamic captureJson = JsonConvert.DeserializeObject(result)!;

                if ((string)captureJson.status != "COMPLETED")
                    throw new Exception($"PayPal capture failed: {(string)captureJson.status}");

                string captureId = (string)captureJson.purchase_units[0].payments.captures[0].id;

                payment.MarkSuccess(captureId);
                _unit.Payments.Update(payment);

                var cartItems = await _unit.Carts.GetCartAsync(payment.AccountId);

                if (!cartItems.Any())
                    throw new Exception($"Cart is empty for accountId: {payment.AccountId}");

                // ← Stock validation
                foreach (var item in cartItems)
                {
                    var product = await _unit.Products.GetByIdAsync(item.ProductId);

                    if (product == null)
                        throw new Exception($"Product not found: {item.ProductId}");

                    if (product.Stock < item.Quantity)
                        throw new Exception($"Insufficient stock for: {product.Name}. Available: {product.Stock}, Requested: {item.Quantity}");
                }

                var deliveryAddress = await _unit.Address.GetDefaultAsync(payment.AccountId);
                if (deliveryAddress == null)
                    throw new Exception("No default address found. Please add a delivery address.");

                var total = cartItems.Sum(x => x.Product.Price * x.Quantity);
                decimal usdTotal = Math.Round(total/84, 2);

                var transaction = new ECommerce.Data.Models.Transaction(
                    payment.AccountId,
                    payment.UserId,
                    deliveryAddress.Id,
                    total
                );

                await _unit.Transactions.AddAsync(transaction);
                await _unit.SaveAsync();
                payment.SetTransactionId(transaction.Id);
                _unit.Payments.Update(payment);

                foreach (var item in cartItems)
                {
                    await _unit.Transactions.AddItemAsync(new TransactionItem(
                        transaction.Id,
                        item.ProductId,
                        item.Quantity,
                        item.Product.Price
                    ));

                    var product = await _unit.Products.GetByIdAsync(item.ProductId);
                    product.ReduceStock(item.Quantity);

                    await _unit.OwnedProducts.AddAsync(new OwnedProduct(
                        payment.AccountId,
                        item.ProductId,
                        item.Product.Price));
                }

                await _unit.Carts.ClearCartAsync(payment.AccountId);
                await _unit.SaveAsync();
                await dbTransaction.CommitAsync();

                var user = await _unit.Users.GetByIdAsync(payment.UserId);
                var accountId = payment.AccountId;
                var email = user.Email;

                // ─── Xero Sync ────────────────────────────────────────
                try
                {
                    string invoiceId = payment.XeroInvoiceId;

                    if (string.IsNullOrEmpty(invoiceId))
                    {
                        _logger.LogInformation("Calling Xero...");

                        invoiceId = await _xeroService.CreateInvoice(transaction, email);
                        _logger.LogInformation("Invoice Created: {invoiceId}",invoiceId);

                        payment.SetXeroInvoice(invoiceId);
                        _unit.Payments.Update(payment);
                        await _unit.SaveAsync();
                    }

                    await _xeroService.MarkInvoiceAsPaid(
                        invoiceId,
                        transaction.TotalAmount,
                        payment.PayPalPaymentId ?? payment.OrderId);

                    _logger.LogInformation("Invoice marked as paid: {InvoiceId}", invoiceId);
                }
                catch (Exception ex)
                {
                    _logger.LogError("Xero Error");
                    _logger.LogError("Xero sync failed....");
                }

                // ─── Send Success Invoice Email ───────────────────────
                var invoice = new InvoiceDto
                {
                    ToEmail = user.Email,
                    CustomerName = user.AccountName,
                    TransactionId = transaction.Id,
                    OrderId = payment.OrderId,
                    OrderDate = transaction.CreatedAt,
                    EstimatedDeliveryDate = transaction.CreatedAt.AddDays(7),
                    TotalAmount = transaction.TotalAmount,
                    Street = deliveryAddress.Street,
                    City = deliveryAddress.City,
                    State = deliveryAddress.State,
                    PinCode = deliveryAddress.PinCode,
                    Country = deliveryAddress.Country,
                    Items = cartItems.Select(i => new InvoiceItemDto
                    {
                        ProductName = i.Product.Name,
                        Quantity = i.Quantity,
                        Price = i.Product.Price
                    }).ToList()
                };

                await _emailService.SendInvoiceAsync(invoice);
            }
            catch (Exception ex)
            {
                await dbTransaction.RollbackAsync();
                payment.MarkFailed();
                await _unit.SaveAsync();

                _logger.LogError(ex, "Payment Failed for OrderId: {OrderId}", payment.OrderId);

                // ─── Send Payment Failed Email ────────────────────────
                try
                {
                    var user = await _unit.Users.GetByIdAsync(payment.UserId);
                    await _emailService.SendPaymentFailedAsync(new PaymentFailedDto
                    {
                        ToEmail = user.Email,
                        CustomerName = user.AccountName,
                        OrderId = payment.OrderId,
                        Amount = payment.Amount,
                        FailedAt = DateTime.UtcNow
                    });
                }
                catch (Exception emailEx)
                {
                    _logger.LogError(emailEx, "Failed to send failure email for OrderId: {OrderId}", payment.OrderId);
                }

                throw new Exception($"ConfirmPayment failed: {ex.Message}", ex);
            }
        }

        public async Task RetryPayment(string orderId)
        {
            var payment = await _unit.Payments.GetByPaypalOrderIdAsync(orderId);

            if (payment == null)
                throw new Exception("Payment not found");

            if (payment.Status != "Failed")
                throw new Exception("Only failed payments can be retried");

            await ConfirmPayment(orderId);
        }
    }
}