using ECommerce.Data.Models;

namespace ECommerce.Repository.Interfaces
{
    public interface IAddressRepository : ICrudBaseRepository<Address>
    {
        Task<List<Address>> GetByAccountIdAsync(int accountId);
        Task ResetDefaultAsync(int accountId);
        Task<Address?> GetDefaultAsync(int accountId);
    }
}
