using ECommerce.Data.Models;

namespace ECommerce.Services.Interface
{
    public interface IAddressService
    {
        Task AddAddress(int userId, int accountId, string type, string street, string city, string state, string pin, string country);
        Task<List<Address>> GetAddresses(int userId, int accountId);
        Task UpdateAddress(int userId, Address address);
        Task DeleteAddress(int userId, int addressId);
        Task SetDefault(int userId, int accountId, int addressId);
       
    }
}
