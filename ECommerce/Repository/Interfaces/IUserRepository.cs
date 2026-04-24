using ECommerce.Data.Models;

namespace ECommerce.Repository.Interfaces
{
    public interface IUserRepository 
    {
        Task<User> GetByEmailAsync(string email);
        Task AddAsync(User user);
        Task<User?> GetByIdAsync(int id);  // ← add this
        void Remove(User user);
        void Update(User user);
        Task<List<User>> GetAllAsync(); 
    }
}
