using ECommerce.Data;
using ECommerce.Data.Models;
using ECommerce.Data.Models.DTO;
using ECommerce.Data.Models.Enums;
using ECommerce.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace ECommerce.Repository
{
    public class TransactionRepository : CrudBaseRepository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(AppDbContext context) : base(context) { }

        public  async Task<Transaction?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(t => t.Items)
                .ThenInclude(i => i.Product).FirstOrDefaultAsync(t => t.Id == id);
        }
   
        public async Task<List<Transaction>> GetByAccountAsync(int accountId)
        {
            return await _dbSet.Where(x => x.AccountId == accountId).ToListAsync();
        }

        public async Task<List<Transaction>> GetFilteredAsync(TransactionFilterDto filter)
        {
            var query = _dbSet.AsQueryable();

            if (!string.IsNullOrEmpty(filter.Status))
            {
                if (Enum.TryParse<TransactionStatus>(filter.Status, true, out var status))
                {
                    query = query.Where(x => x.Status == status);
                }
            }

            if (filter.FromDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt >= filter.FromDate.Value);
            }

            if (filter.ToDate.HasValue)
            {
                query = query.Where(x => x.CreatedAt <= filter.ToDate.Value);
            }

            if (filter.MinAmount.HasValue)
            {
                query = query.Where(x => x.TotalAmount >= filter.MinAmount.Value);
            }

            if (filter.MaxAmount.HasValue)
            {
                query = query.Where(x => x.TotalAmount <= filter.MaxAmount.Value);
            }

            if (!string.IsNullOrEmpty(filter.SortBy))
            {
                query = filter.SortBy.ToLower() switch
                {
                    "amount" => query.OrderBy(x => x.TotalAmount),
                    _ => query.OrderByDescending(x => x.CreatedAt)
                };
            }

            return await query.ToListAsync();
        }

        public async Task AddItemAsync(TransactionItem item)
        {
            await _dbContext.TransactionItems.AddAsync(item);
            await _dbContext.SaveChangesAsync();
        }
    }
}
