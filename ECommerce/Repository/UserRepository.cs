using ECommerce.Data;
using Microsoft.EntityFrameworkCore;
using ECommerce.Repository.Interfaces;
using ECommerce.Data.Models;

namespace ECommerce.Repository
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users
                .Include(u => u.UserAccounts)
                .FirstOrDefaultAsync(u => u.Id == id);
        }

        public void Remove(User user)
        {
            _context.Users.Remove(user);
        }
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<User> GetByEmailAsync(string email)
        {
            return await _context.Users.Include(u => u.UserAccounts).FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }

        public void Update(User user)
        {
            _context.Users.Update(user);
        }

        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }
                    

    }
}
