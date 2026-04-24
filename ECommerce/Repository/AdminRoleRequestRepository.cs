using ECommerce.Data;
using ECommerce.Data.Models;
using ECommerce.Data.Models.Enums;
using ECommerce.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Repository
{
    public class AdminRoleRequestRepository : IAdminRoleRequestRepository
    {
        private readonly AppDbContext _context;

        public AdminRoleRequestRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(AdminRoleRequest request)
        {
            await _context.AdminRoleRequests.AddAsync(request);
        }

        public async Task<AdminRoleRequest?> GetByIdAsync(int id)
        {
            return await _context.AdminRoleRequests
                .Include(r => r.RequestedByUser)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<List<AdminRoleRequest>> GetPendingAsync()
        {
            return await _context.AdminRoleRequests
                .Include(r => r.RequestedByUser)
                .Where(r => r.Status == AdminRoleRequestStatus.Pending)
                .OrderBy(r => r.RequestedAt)
                .ToListAsync();
        }

        public async Task<bool> HasPendingRequestAsync(int userId)
        {
            return await _context.AdminRoleRequests
                .AnyAsync(r => r.RequestedByUserId == userId &&
                               r.Status == AdminRoleRequestStatus.Pending);
        }


    }
}
