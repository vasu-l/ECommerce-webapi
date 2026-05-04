using ECommerce.Data;
using ECommerce.Data.Models;
using ECommerce.Data.Models.Enums;
using ECommerce.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Repository
{
    public class AdminRoleRequestRepository : CrudBaseRepository<AdminRoleRequest> , IAdminRoleRequestRepository
    {
        public AdminRoleRequestRepository(AppDbContext context) : base(context) { }
        
        public async Task AddAsync(AdminRoleRequest request)
        {
            await _dbSet.AddAsync(request);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(AdminRoleRequest request)
        {
            _dbSet.Update(request);
            await _dbContext.SaveChangesAsync(); 
        }
        public async Task<AdminRoleRequest?> GetByIdAsync(int id)
        {
            return await _dbContext.AdminRoleRequests
                .Include(r => r.RequestedByUser)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<AdminRoleRequest>> GetPendingAsync()
        {
            return await _dbContext.AdminRoleRequests
                .Include(r => r.RequestedByUser)
                .Where(r => r.Status == AdminRoleRequestStatus.Pending)
                .OrderBy(r => r.RequestedAt)
                .ToListAsync();
        }

        public async Task<bool> HasPendingRequestAsync(int userId)
        {
            return await _dbContext.AdminRoleRequests
                .AnyAsync(r => r.RequestedByUserId == userId &&
                               r.Status == AdminRoleRequestStatus.Pending);
        }


    }
}
