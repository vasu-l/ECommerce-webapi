namespace ECommerce.Constants
{
    public class XeroConstants
    {
        public const string IdentityTokenUrl = "https://identity.xero.com/connect/token";
        public const string ConnectionsUrl = "https://api.xero.com/connections";
        public const string AccountingBaseUrl = "https://api.xero.com/api.xro/2.0";

        public const string ContactsEndpoint = "Contacts";
        public const string InvoicesEndpoint = "Invoices";
        public const string PaymentsEndpoint = "Payments";

        public const string InvoiceType = "ACCREC";
        public const string InvoiceStatus = "AUTHORISED";
        public const string Currency = "INR";
        public const string TaxType = "NONE";
        public const string PhoneTypeMobile = "MOBILE";

        public const string SalesAccountCode = "200";
        public const string BankAccountCode = "459";
        public const string AuthorizationCodeGrantType = "authorization_code";
        public const string RefreshTokenGrantType = "refresh_token";
        public const string InvoiceStatusCancelled = "CLOSED";

        public const string ClientIdKey = "Xero:ClientId";
        public const string ClientSecretKey = "Xero:ClientSecret";
        public const string RedirectUriKey = "Xero:RedirectUri";

        public const string GrantTypeKey = "grant_type";
        public const string CodeKey = "code";
        public const string RedirectUriFormKey = "redirect_uri";
        public const string RefreshTokenKey = "refresh_token";

        public const string BasicScheme = "Basic";
        public const string BearerScheme = "Bearer";
        public const string TenantHeaderKey = "Xero-tenant-id";

        public const string JsonContentType = "application/json";
        public const string DateFormat = "yyyy-MM-dd";
        public const string DefaultPhoneNumber = "";

        public const int TokenExpiryBufferSeconds = 60;
        public const int InvoiceDueDays = 0;

        public const bool SentToContact = true;

        public const string InvoiceStatusAuthorized = "AUTHORISED";
        public const string InvoiceStatusVoided = "VOIDED";

        public const string ProductDescriptionFormat = "Product {0}";
        public const string ErrorSeparator = ", ";

        public const string InvalidContactResponseMessage = "Invalid Xero contact response";
        public const string InvalidInvoiceResponseMessage = "Invalid Xero invoice response";
        public const string InvalidTokenResponseMessage = "Invalid token response from Xero";
        public const string InvalidRefreshTokenResponseMessage = "Invalid refresh token response from Xero";
        public const string NoTenantFoundMessage = "No tenant found for this Xero connection";
        public const string ConnectionNotFoundMessage = "Xero connection not found";

        public const string XeroApiFailedLogMessage = "Xero API failed: {Response}";
        public const string XeroApiFailedExceptionMessage = "Xero API failed: {0}";
        public const string InvoiceValidationFailedMessage = "Xero invoice validation failed: {0}";
        public const string ConfigMissingMessage = "{0} is missing in appsettings.json";
    }
}
