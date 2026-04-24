using ECommerce.Data.Models;

namespace ECommerce.Repository.Interfaces
{
    public interface IAddressRepository
    {
        Task<List<Address>> GetByAccountIdAsync(int accountId);
        Task<Address> GetByIdAsync(int id);
        Task AddAsync(Address address);
        Task UpdateAsync(Address address);
        Task DeleteAsync(Address address);
        Task ResetDefaultAsync(int accountId);
        Task<Address?> GetDefaultAsync(int accountId);
    }
}
