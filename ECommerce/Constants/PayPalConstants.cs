namespace ECommerce.Constants
{
    public static class PayPalConstants
    {
        public const string ModeKey = "PayPal:Mode";
        public const string ClientIdKey = "PayPal:ClientId";
        public const string ClientSecretKey = "PayPal:ClientSecret";
        public const string ReturnUrlKey = "PayPal:ReturnUrl";
        public const string CancelUrlKey = "PayPal:CancelUrl";

        public const string LiveMode = "live";
        public const string LiveBaseUrl = "https://api-m.paypal.com";
        public const string SandboxBaseUrl = "https://api-m.sandbox.paypal.com";

        public const string TokenEndpoint = "/v1/oauth2/token";
        public const string CreateOrderEndpoint = "/v2/checkout/orders";
        public const string CaptureOrderEndpoint = "/v2/checkout/orders/{0}/capture";

        public const string BasicScheme = "Basic";
        public const string BearerScheme = "Bearer";

        public const string GrantTypeKey = "grant_type";
        public const string ClientCredentials = "client_credentials";

        public const string IntentCapture = "CAPTURE";
        public const string CurrencyUsd = "USD";
        public const string PaymentMethodPayPal = "PayPal";
        public const string BrandName = "ECommerce";
        public const string PayNow = "PAY_NOW";

        public const string PreferHeader = "Prefer";
        public const string ReturnRepresentation = "return=representation";

        public const string JsonContentType = "application/json";
        public const string EmptyJson = "{}";

        public const decimal InrToUsdRate = 84m;
        public const string AmountFormat = "F2";

        public const string StatusSuccess = "Success";
        public const string StatusFailed = "Failed";
        public const string StatusCompleted = "COMPLETED";

        public const int EstimatedDeliveryDays = 7;

        public const string CartEmptyMessage = "Cart is empty";
        public const string PaymentNotFoundMessage = "Payment not found";
        public const string OnlyFailedPaymentsRetryMessage = "Only failed payments can be retried";
        public const string DefaultAddressMissingMessage = "No default address found. Please add a delivery address.";

        public const string PayPalTokenErrorMessage = "PayPal token error: {0}";
        public const string PayPalOrderErrorMessage = "PayPal order error: {0}";
        public const string PayPalCaptureErrorMessage = "PayPal capture error: {0}";
        public const string PayPalCaptureFailedMessage = "PayPal capture failed: {0}";
        public const string ConfirmPaymentFailedMessage = "ConfirmPayment failed: {0}";

        public const string OrderDescriptionFormat = "Order for account {0}";
        public const string CartEmptyForAccountMessage = "Cart is empty for accountId: {0}";
        public const string ProductNotFoundMessage = "Product not found: {0}";
        public const string InsufficientStockMessage = "Insufficient stock for: {0}. Available: {1}, Requested: {2}";

        public const string CallingXeroLogMessage = "Calling Xero...";
        public const string InvoiceMarkedAsPaidLogMessage = "Invoice marked as paid: {InvoiceId}";
        public const string XeroSyncFailedLogMessage = "Xero sync failed";
        public const string XeroInvoiceVoidFailedLogMessage = "Failed to void Xero invoice {InvoiceId}";
        public const string PaymentFailedLogMessage = "Payment failed for OrderId: {OrderId}";
        public const string PaymentFailedEmailLogMessage = "Failed to send failure email for OrderId: {OrderId}";
    }
}