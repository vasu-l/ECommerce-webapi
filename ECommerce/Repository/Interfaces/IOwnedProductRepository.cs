using ECommerce.Data.Models;

namespace ECommerce.Repository.Interfaces
{
    public interface IOwnedProductRepository
    {
        Task AddAsync(OwnedProduct ownedProduct);

        Task<List<OwnedProduct>> GetByAccountAsync(int accountId);

        Task<List<OwnedProduct>> GetRecentAsync(int accountId);
    }
}
