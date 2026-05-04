using ECommerce.Constants;
using ECommerce.Data.Models;
using ECommerce.Data.Models.Enums;
using ECommerce.Repository.Interfaces;
using ECommerce.Services.Interface;

namespace ECommerce.Services
{
    public class AccountService : IAccountService
    {
        private readonly IunitOfWork _unit;

        public AccountService(IunitOfWork unit)
        {
            _unit = unit;
        }

        public async Task AddUserToAccount(int ownerId, int userId, int accountId, AccountRole role)
        {
            var owner = await _unit.UsersAccount.GetUserAccountAsync(ownerId, accountId);

            if (owner == null || owner.Role != AccountRole.Owner)
            {
                throw new Exception("Only owner can add users");
            }

            var existing = await _unit.UsersAccount.GetUserAccountAsync(userId, accountId);

            if (existing != null)
            {
                throw new Exception("User already in account");
            }

            var mapping = new UserAccount(userId, accountId, role);
            

            await _unit.UsersAccount.AddUserToAccountAsync(mapping);

           

        }

        public async Task ChangeUserRole(int ownerId, int userId, int accountId, AccountRole newRole)
        {
            var owner = await _unit.UsersAccount
                .GetUserAccountAsync(ownerId, accountId);

            if (owner == null || owner.Role != AccountRole.Owner)
                throw new Exception("Only owner can change roles");

            var user = await _unit.UsersAccount.GetUserAccountAsync(userId, accountId);

            if (user == null)
                throw new Exception("User not found");

            var account = await _unit.Accounts.GetByIdAsync(accountId);

            if (account == null)
                throw new Exception("Account not found");

            if (account.OwnerUserId == userId && newRole != AccountRole.Owner)
                throw new Exception("Transfer ownership before demoting the current owner");

            user.ChangeRole(newRole);

            await _unit.UsersAccount.UpdateRoleAsync(user);

            
        }

        public async Task RemoveUser(int ownerId, int userId, int accountId)
        {
            var owner = await _unit.UsersAccount.GetUserAccountAsync(ownerId, accountId);

            if (owner == null || owner.Role != AccountRole.Owner)
                throw new Exception("Only owner can remove users");

            var account = await _unit.Accounts.GetByIdAsync(accountId);
            if (account == null)
                throw new Exception("Account not found");


            if (account.OwnerUserId == userId)
            {
                throw new Exception("Transfer ownership before removing the current owner");
            }

            var user = await _unit.UsersAccount.GetUserAccountAsync(userId, accountId);

            if (user == null)
                throw new Exception("User not found");

            await _unit.UsersAccount.RemoveUserAsync(user);

            

        }

        public async Task TransferOwnership(int currentOwnerId, int newOwnerId, int accountId)
        {
            var currentOwner = await _unit.UsersAccount.GetUserAccountAsync(currentOwnerId, accountId);

            if (currentOwner == null || currentOwner.Role != AccountRole.Owner)
                throw new Exception("Only current owner can transfer ownership");

            var newOwner = await _unit.UsersAccount.GetUserAccountAsync(newOwnerId, accountId);

            if (newOwner == null)
                throw new Exception("New owner must belong to the same account");

            var account = await _unit.Accounts.GetByIdAsync(accountId);
            if (account == null)
                throw new Exception("Account not found");

            var newOwnerUser = await _unit.Users.GetByIdAsync(newOwnerId);
            if (newOwnerUser == null)
                throw new Exception("New owner user not found");

            currentOwner.ChangeRole(AccountRole.User);
            newOwner.ChangeRole(AccountRole.Owner);

            await _unit.UsersAccount.UpdateRoleAsync(currentOwner);
            await _unit.UsersAccount.UpdateRoleAsync(newOwner);

            account.TransferOwnership(newOwnerId, newOwnerUser.AccountName);
            await _unit.Accounts.Update(account);

            
        }

        public async Task<AccountRole> GetUserRoleAsync(int userId, int accountId)
        {
            var mapping = await _unit.UsersAccount.GetUserAccountAsync(userId, accountId);

            if (mapping == null)
                throw new Exception(ValidationMessages.UserNotInAccount);

            return mapping.Role;
        }
    }
}

