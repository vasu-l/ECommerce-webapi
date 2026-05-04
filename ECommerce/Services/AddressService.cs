using ECommerce.Constants;
using ECommerce.Data.Models;
using ECommerce.Data.Models.Enums;
using ECommerce.Repository;
using ECommerce.Repository.Interfaces;
using ECommerce.Services.Interface;

namespace ECommerce.Services
{
    public class AddressService : CrudBaseService<Address>, IAddressService
    {
        private readonly IunitOfWork _unit;
        private readonly IAccountService _accountService;

        public AddressService(ICrudBaseRepository<Address> crudBaseRepository, IunitOfWork unit, IAccountService accountService) : base(crudBaseRepository, unit)
        {
            _unit = unit;
            _accountService = accountService;
        }

        public async Task AddAddress(int userId, int accountId, string type, string street, string city, string state, string pin, string country)
        {
            await _accountService.GetUserRoleAsync(userId, accountId);

            var address = new Address(accountId, type, street, city, state, pin, country);

            await AddAsync(address);
        }

        public async Task<List<Address>> GetAddresses(int userId, int accountId)
        {
            await _accountService.GetUserRoleAsync(userId, accountId);

            return await _unit.Address.GetByAccountIdAsync(accountId);
        }

        public async Task UpdateAddress(int userId, Address address)
        {
            var role = await _accountService.GetUserRoleAsync(userId, address.AccountId);

            if (role == AccountRole.User)
                throw new Exception(ValidationMessages.NoPermission);

            await Update(address);
        }

        public async Task DeleteAddress(int userId, int addressId)
        {
            var address = await _unit.Address.GetByIdAsync(addressId);

            if (address == null)
                throw new Exception(ValidationMessages.AddressNotFound);

            var role = await _accountService.GetUserRoleAsync(userId, address.AccountId);

            if (role == AccountRole.User)
                throw new Exception(ValidationMessages.NoPermission);

            await Delete(addressId);
        }

        public async Task SetDefault(int userId, int accountId, int addressId)
        {
            await _accountService.GetUserRoleAsync(userId, accountId);

            var address = await _unit.Address.GetByIdAsync(addressId);

            if (address == null)
                throw new Exception(ValidationMessages.AddressNotFound);

            await _unit.Address.ResetDefaultAsync(accountId);

            address.SetDefault();

            await Update(address);
        }
    }
}