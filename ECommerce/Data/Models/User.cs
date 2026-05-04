using ECommerce.Data.Models.Enums;

namespace ECommerce.Data.Models
{
    public class User
    {
        public int Id { get; private set; }
        public PlatformRole Role { get; private set; }
        public string Email { get; private set; }
        public string Password {  get; private set; }
        public string AccountName {  get; private set; }
        public string PhoneNumber {  get; private set; }
        public bool IsActive { get; set; } 
        public DateTime CreatedAt { get; private set; }
        public string? XeroContactId {  get; private set; }

        public ICollection<UserAccount> UserAccounts { get;  private set; } = new List<UserAccount>();

        protected User() { }

        public User(string email, string name, string password, string phone)
        {
            Email = email;
            AccountName = name;
            Password = password;
            PhoneNumber = phone;
            Role = PlatformRole.User;
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
        }
        
        public void MakeAdmin()
        {
            Role = PlatformRole.Admin;
        }

        public void Activate()
        {
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
        }

        public void UpdatePassword(string newPasswordHash)
        {
            Password = newPasswordHash;
        }

        public void UpdateAccountName(string newName)
        {
            AccountName = newName;
        }

        public void UpdateXeroContactId(string contactId)
        {
            XeroContactId = contactId;  
        }
    }
}
