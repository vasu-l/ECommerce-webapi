using ECommerce.Data;
using ECommerce.Data.Models;
using ECommerce.Data.Models.DTO;
using ECommerce.Data.Models.Enums;
using ECommerce.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace ECommerce.Repository
{
    public class TransactionRepository : ITransactionRepository
    {
        private readonly AppDbContext _context;

        public TransactionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Transaction?> GetByIdAsync(int id)
        {
            return await _context.Transactions
                .Include(t => t.Items)
                .ThenInclude(i => i.Product).FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<List<Transaction>> GetAllAsync()
        {
            return await _context.Transactions.ToListAsync();
        }

        public async Task AddAsync(Transaction transaction)
        {

            await _context.Transactions.AddAsync(transaction);

        }

        public async Task UpdateAsync(Transaction transaction)
        {
            _context.Transactions.Update(transaction);
            await Task.CompletedTask;
        }

        public async Task<List<Transaction>> GetByAccountAsync(int accountId)
        {
            return await _context.Transactions.Where(x => x.AccountId == accountId).ToListAsync();
        }

        public async Task<List<Transaction>> GetFilteredAsync(TransactionFilterDto filter)
        {
            var query = _context.Transactions.AsQueryable();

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
            await _context.TransactionItems.AddAsync(item);
        }
    }
}
