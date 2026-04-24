using ECommerce.Data.Models;
using ECommerce.Data.Models.Enums;
using ECommerce.Repository.Interfaces;
using ECommerce.Services.Interface;

namespace ECommerce.Services
{
    public class AddressService : IAddressService
    {
        private readonly IunitOfWork _unit;

        public AddressService(IunitOfWork unit)
        {
            _unit = unit;
        }

        public async Task<AccountRole> GetUserRole(int userId, int accountId)
        {
            var mapping = await _unit.UsersAccount.GetUserAccountAsync(userId, accountId);

            if (mapping == null)
            {
                throw new Exception("User not part of account");
            }

            return mapping.Role;
        }

        public async Task AddAddress(int userId, int accountId,string type, string street, string city, string state, string pin, string country) 
        {
            var role = await GetUserRole(userId, accountId);

            if (role == AccountRole.User)
            {
                throw new Exception("Denied permission");
            }

            var address = new Address(accountId, type, street, city, state, pin, country);
           
            await _unit.Address.AddAsync(address);
            await _unit.SaveChangesAsync();
        }

        public async Task<List<Address>> GetAddresses(int userId, int accountId)
        {
            await GetUserRole(userId, accountId);

            return await _unit.Address.GetByAccountIdAsync(accountId);
        }

        public async Task UpdateAddress(int userId, Address address)
        {
            var role = await GetUserRole(userId, address.AccountId);

            if (role == AccountRole.User)
            {
                throw new Exception("No permission");
            }

            await _unit.Address.UpdateAsync(address);
            await _unit.SaveChangesAsync();
        }

        public async Task DeleteAddress(int userId, int addressId)
        {
            var address = await _unit.Address.GetByIdAsync(addressId);

            var role = await GetUserRole(userId, address.AccountId);

            if (role == AccountRole.User)
                throw new Exception("No permission");

            await _unit.Address.DeleteAsync(address);
            await _unit.SaveChangesAsync();
        }

        public async Task SetDefault(int userId, int accountId, int addressId)
        {
            var role = await GetUserRole(userId, accountId);

            if (role == AccountRole.User)
                throw new Exception("No permission");

            await _unit.Address.ResetDefaultAsync(accountId);

            var address = await _unit.Address.GetByIdAsync(addressId);

            address.SetDefault();

            await _unit.SaveChangesAsync();
        }



    }
}

