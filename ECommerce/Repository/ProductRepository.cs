using ECommerce.Data;
using ECommerce.Data.Models;
using ECommerce.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Product product)
        {
            await _context.Products.AddAsync(product);
        }

        public async Task UpdateAsync(Product product)
        {
            _context.Products.Update(product);

            await Task.CompletedTask;
        }

        public async Task DeleteAsync(Product product)
        {
            _context.Products.Remove(product);

            await Task.CompletedTask;
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            return await _context.Products.FindAsync(id);


        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products
                .Where(x => x.IsActive)
                .ToListAsync();
        }

        public async Task<List<Product>> FilterAsync(string category, decimal? minPrice, decimal? maxPrice)
        {
            var query = _context.Products.Where(x => x.IsActive);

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
