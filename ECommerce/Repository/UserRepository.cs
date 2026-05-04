using ECommerce.Data;
using Microsoft.EntityFrameworkCore;
using ECommerce.Repository.Interfaces;
using ECommerce.Data.Models;

namespace ECommerce.Repository
{
    public class UserRepository : CrudBaseRepository<User> , IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context) { }
        public  async Task<User?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(u => u.UserAccounts)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

       

        public async Task<User> GetByEmailAsync(string email)
        {
            return await _dbSet.Include(u => u.UserAccounts).FirstOrDefaultAsync(u => u.Email == email);
        }         

    }
}
