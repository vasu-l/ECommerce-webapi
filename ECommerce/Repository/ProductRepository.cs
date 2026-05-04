using ECommerce.Data;
using ECommerce.Data.Models;
using ECommerce.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Repository
{
    public class ProductRepository : CrudBaseRepository<Product>, IProductRepository
    {
        
        public ProductRepository(AppDbContext context) : base(context) { }

        public  async Task<List<Product>> GetAllAsync()
        {
            return await _dbSet
                .Where(x => x.IsActive)
                .ToListAsync();
        }

        public async Task<List<Product>> FilterAsync(string category, decimal? minPrice, decimal? maxPrice)
        {
            var query = _dbSet.Where(x => x.IsActive);

            if (!string.IsNullOrEmpty(category))
                query = query.Where(x => x.Category == category);

            if (minPrice.HasValue)
                query = query.Where(x => x.Price >= minPrice);

            if (maxPrice.HasValue)
                query = query.Where(x => x.Price <= maxPrice);

            return await query.ToListAsync();
        }
    }

}
