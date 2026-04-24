using ECommerce.Data.Models;

namespace ECommerce.Repository.Interfaces
{
    public interface IXeroIntegrationRepository
    {
        Task<XeroAccount?> GetByAccountIdAsync(int accountId);
        Task<XeroAccount?> GetActiveAsync();
        Task AddAsync(XeroAccount account);
        void Update(XeroAccount account);
    }
}
