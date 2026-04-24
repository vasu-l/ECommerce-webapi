using ECommerce.Data.Models.Enums;

namespace ECommerce.Data.Models
{
    public class UserAccount
    {
        
        public int UserId {  get; private set; }
        public int AccountId { get; private set; }
        public AccountRole Role {  get; private set; }
        public User User { get; private set; }
        public Account Account { get; private set; }
        internal UserAccount() { }

        public UserAccount(int userId, int accountId, AccountRole role)
        {
            UserId = userId;
            AccountId = accountId;
            Role = role;
        }

        #region ChangeRole
        /// <summary>
        /// it is used for changing the role 
        /// </summary>
        /// <param name="newRole"></param>
        /// <exception cref="InvalidOperationException"></exception>
        public void ChangeRole(AccountRole newRole)
        {
            if (Role == newRole)
                throw new InvalidOperationException($"User already has role {newRole}.");
            Role = newRole;
        }
        #endregion
    }
}
