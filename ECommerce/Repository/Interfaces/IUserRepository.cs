using ECommerce.Data.Models;

namespace ECommerce.Repository.Interfaces
{
    public interface IUserRepository : ICrudBaseRepository<User>
    {
        Task<User> GetByEmailAsync(string email);
       
    }
}
