using ECommerce.Constants;
using ECommerce.Data.Models;
using ECommerce.Data.Models.DTO;
using ECommerce.Data.Models.Enums;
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

        private string GetBaseUrl()
        {
            return _config[PayPalConstants.ModeKey] == PayPalConstants.LiveMode
                ? PayPalConstants.LiveBaseUrl
                : PayPalConstants.SandboxBaseUrl;
        }

        private async Task<string> GetAccessTokenAsync()
        {
            var clientId = GetRequiredConfig(PayPalConstants.ClientIdKey);
            var clientSecret = GetRequiredConfig(PayPalConstants.ClientSecretKey);

            var credentials = Convert.ToBase64String(
                Encoding.UTF8.GetBytes($"{clientId}:{clientSecret}")
            );

            var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{GetBaseUrl()}{PayPalConstants.TokenEndpoint}"
            );

            request.Headers.Authorization =
                new AuthenticationHeaderValue(PayPalConstants.BasicScheme, credentials);

            request.Content = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>(
                    PayPalConstants.GrantTypeKey,
                    PayPalConstants.ClientCredentials
                )
            });

            var response = await _http.SendAsync(request);
            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception(string.Format(PayPalConstants.PayPalTokenErrorMessage, result));
            }

            dynamic json = JsonConvert.DeserializeObject(result)!;
            return (string)json.access_token;
        }

        public async Task<PayPalOrderResponse> CreateOrder(int accountId, int userId)
        {
            var cartItems = await _unit.Carts.GetCartAsync(accountId);

            if (!cartItems.Any())
            {
                throw new Exception(PayPalConstants.CartEmptyMessage);
            }

            foreach (var item in cartItems)
            {
                var product = await _unit.Products.GetByIdAsync(item.ProductId);

                if (product == null)
                {
                    throw new Exception(
                        string.Format(PayPalConstants.ProductNotFoundMessage, item.ProductId)
                    );
                }

                if (product.Stock < item.Quantity)
                {
                    throw new Exception(
                        string.Format(
                            PayPalConstants.InsufficientStockMessage,
                            product.Name,
                            product.Stock,
                            item.Quantity
                        )
                    );
                }
            }

            var deliveryAddress = await _unit.Address.GetDefaultAsync(accountId);

            if (deliveryAddress == null)
            {
                throw new Exception(PayPalConstants.DefaultAddressMissingMessage);
            }

            var total = cartItems.Sum(x => x.Product.Price * x.Quantity);
            var usdTotal = Math.Round(total / PayPalConstants.InrToUsdRate, 2);

            var payment = new Payment(
                accountId,
                userId,
                total,
                PayPalConstants.PaymentMethodPayPal,
                string.Empty
            );

            await _unit.Payments.AddAsync(payment);

            var transaction = new Transaction(
                accountId,
                userId,
                deliveryAddress.Id,
                total
            );

            foreach (var item in cartItems)
            {
                transaction.Items.Add(new TransactionItem(
                    transaction.Id,
                    item.ProductId,
                    item.Quantity,
                    item.Product.Price
                ));
            }

            var account = await _unit.Accounts.GetByIdAsync(accountId);

            var accessToken = await GetAccessTokenAsync();

            var payload = new
            {
                intent = PayPalConstants.IntentCapture,
                purchase_units = new[]
                {
            new
            {
                amount = new
                {
                    currency_code = PayPalConstants.CurrencyUsd,
                    value = usdTotal.ToString(PayPalConstants.AmountFormat)
                },
                reference_id = accountId.ToString(),
                description = string.Format(
                    PayPalConstants.OrderDescriptionFormat,
                    accountId
                )
            }
        },
                application_context = new
                {
                    return_url = GetRequiredConfig(PayPalConstants.ReturnUrlKey),
                    cancel_url = GetRequiredConfig(PayPalConstants.CancelUrlKey),
                    brand_name = PayPalConstants.BrandName,
                    user_action = PayPalConstants.PayNow
                }
            };

            var request = new HttpRequestMessage(
                HttpMethod.Post,
                $"{GetBaseUrl()}{PayPalConstants.CreateOrderEndpoint}"
            );

            request.Headers.Authorization =
                new AuthenticationHeaderValue(PayPalConstants.BearerScheme, accessToken);

            request.Headers.Add(
                PayPalConstants.PreferHeader,
                PayPalConstants.ReturnRepresentation
            );

            request.Content = new StringContent(
                JsonConvert.SerializeObject(payload),
                Encoding.UTF8,
                PayPalConstants.JsonContentType
            );

            var response = await _http.SendAsync(request);
            var result = await response.Content.ReadAsStringAsync();

            

            dynamic json = JsonConvert.DeserializeObject(result)!;

            string orderId = (string)json.id;
            string approvalUrl = ((IEnumerable<dynamic>)json.links)
                .First(l => (string)l.rel == "approve")
                .href;

           // payment.SetPaypalOrderId(orderId); // add this method if not present
            await _unit.Payments.Update(payment);

            return new PayPalOrderResponse
            {
                OrderId = orderId,
                ApprovalUrl = approvalUrl
            };
        }

        public async Task ConfirmPayment(string orderId)
        {
            var payment = await _unit.Payments.GetByPaypalOrderIdAsync(orderId);

            if (payment == null)
            {
                throw new Exception(PayPalConstants.PaymentNotFoundMessage);
            }

            if (payment.Status == PayPalConstants.StatusSuccess)
            {
                return;
            }

            using var dbTransaction = await _unit.BeginTransactionAsync();

            try
            {
                var cartItems = await _unit.Carts.GetCartAsync(payment.AccountId);

                if (!cartItems.Any())
                {
                    throw new Exception(
                        string.Format(PayPalConstants.CartEmptyForAccountMessage, payment.AccountId)
                    );
                }

                var deliveryAddress = await _unit.Address.GetDefaultAsync(payment.AccountId);

                if (deliveryAddress == null)
                {
                    throw new Exception(PayPalConstants.DefaultAddressMissingMessage);
                }

                foreach (var item in cartItems)
                {
                    var product = await _unit.Products.GetByIdAsync(item.ProductId);

                    if (product == null)
                    {
                        throw new Exception(
                            string.Format(PayPalConstants.ProductNotFoundMessage, item.ProductId)
                        );
                    }

                    if (product.Stock < item.Quantity)
                    {
                        throw new Exception(
                            string.Format(
                                PayPalConstants.InsufficientStockMessage,
                                product.Name,
                                product.Stock,
                                item.Quantity
                            )
                        );
                    }
                }

                var accessToken = await GetAccessTokenAsync();

                var captureEndpoint = string.Format(
                    PayPalConstants.CaptureOrderEndpoint,
                    orderId
                );

                var request = new HttpRequestMessage(
                    HttpMethod.Post,
                    $"{GetBaseUrl()}{captureEndpoint}"
                );

                request.Headers.Authorization =
                    new AuthenticationHeaderValue(PayPalConstants.BearerScheme, accessToken);

                request.Content = new StringContent(
                    PayPalConstants.EmptyJson,
                    Encoding.UTF8,
                    PayPalConstants.JsonContentType
                );

                var response = await _http.SendAsync(request);
                var result = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        string.Format(PayPalConstants.PayPalCaptureErrorMessage, result)
                    );
                }

                dynamic captureJson = JsonConvert.DeserializeObject(result)!;

                if ((string)captureJson.status != PayPalConstants.StatusCompleted)
                {
                    throw new Exception(
                        string.Format(
                            PayPalConstants.PayPalCaptureFailedMessage,
                            (string)captureJson.status
                        )
                    );
                }

                string captureId =
                    (string)captureJson.purchase_units[0].payments.captures[0].id;

                payment.MarkSuccess(captureId);
                await _unit.Payments.Update(payment);

                var total = cartItems.Sum(x => x.Product.Price * x.Quantity);

                var transaction = new Transaction(
                    payment.AccountId,
                    payment.UserId,
                    deliveryAddress.Id,
                    total
                );

                await _unit.Transactions.AddAsync(transaction);

                payment.SetTransactionId(transaction.Id);
                await _unit.Payments.Update(payment);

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
                        item.Product.Price
                    ));
                }

                await _unit.Carts.ClearCartAsync(payment.AccountId);

                var account = await _unit.Accounts.GetByIdAsync(payment.AccountId);

                var invoiceId = await _xeroService.CreateInvoiceAndMarkAsPaid(
                    transaction,
                    account.Name,
                    transaction.TotalAmount,
                    payment.PayPalPaymentId ?? payment.OrderId
                );

                payment.SetXeroInvoice(invoiceId);
                await _unit.Payments.Update(payment);

                await dbTransaction.CommitAsync();

                var user = await _unit.Users.GetByIdAsync(payment.UserId);

                var invoice = new InvoiceDto
                {
                    ToEmail = user.Email,
                    CustomerName = user.AccountName,
                    TransactionId = transaction.Id,
                    OrderId = payment.OrderId,
                    OrderDate = transaction.CreatedAt,
                    EstimatedDeliveryDate = transaction.CreatedAt.AddDays(
                        PayPalConstants.EstimatedDeliveryDays
                    ),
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
                await _unit.Payments.Update(payment);

                if (!string.IsNullOrEmpty(payment.XeroInvoiceId))
                {
                    try
                    {
                        await _xeroService.CancelInvoiceForFailedPaymentAsync(
                            payment.XeroInvoiceId
                        );
                    }
                    catch (Exception xeroEx)
                    {
                        _logger.LogError(
                            xeroEx,
                            PayPalConstants.XeroInvoiceVoidFailedLogMessage,
                            payment.XeroInvoiceId
                        );
                    }
                }

                _logger.LogError(
                    ex,
                    PayPalConstants.PaymentFailedLogMessage,
                    payment.OrderId
                );

                throw new Exception(
                    string.Format(PayPalConstants.ConfirmPaymentFailedMessage, ex.Message),
                    ex
                );
            }
        }

        public async Task RetryPayment(string orderId)
        {
            var payment = await _unit.Payments.GetByPaypalOrderIdAsync(orderId);

            if (payment == null)
            {
                throw new Exception(PayPalConstants.PaymentNotFoundMessage);
            }

            if (payment.Status != PayPalConstants.StatusFailed)
            {
                throw new Exception(PayPalConstants.OnlyFailedPaymentsRetryMessage);
            }

            await ConfirmPayment(orderId);
        }

        private string GetRequiredConfig(string key)
        {
            var value = _config[key];

            if (string.IsNullOrWhiteSpace(value))
            {
                throw new Exception($"{key} is missing in appsettings.json");
            }

            return value;
        }
    }
}