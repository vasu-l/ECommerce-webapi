using Microsoft.Identity.Client;

namespace ECommerce.Data.Models
{
    public class XeroAccount
    {
        public int Id { get; private set; }
        public int AccountId {  get; private set; }
        public Account Account { get; private set; }
        public string TenantId { get; private set; }
        public string AccessToken {  get; private set; }
        public string RefreshToken {  get; private set; }
        public DateTime AccessTokenExpiry { get; private set; }
        public string? Scope { get; private set; }
        public string? TokenType {  get; private set; }
        public bool IsActive {  get; private set; }
        public DateTime CreatedAt {  get; private set; }
        public DateTime UpdateAt { get; private set; }

        protected XeroAccount() { }
        public XeroAccount(int accountId, string tenantId, string accessToken, string refreshToken, DateTime expiresAt)
        {
            AccountId = accountId;
            TenantId = tenantId;
            AccessToken = accessToken;
            RefreshToken = refreshToken;
            AccessTokenExpiry = expiresAt;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
            UpdateAt = DateTime.UtcNow;
        }

        public void UpdateToken(string accessToken, string refreshToken, DateTime accessTokenExpiry)
        {
            AccessToken = accessToken;
            RefreshToken = refreshToken;
            AccessTokenExpiry = accessTokenExpiry;
            UpdateAt = DateTime.UtcNow;
        }

        public void UpdateTenant(string tenantId)
        {
            TenantId = tenantId;
            UpdateAt = DateTime.UtcNow;
        }

        public void Deactivate()
        {
            IsActive = false;
            UpdateAt = DateTime.UtcNow;
        }
    }
}
