using ECommerce.Data.Models;

namespace ECommerce.Repository.Interfaces
{
    public interface IProductRepository
    {
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(Product product);
        Task<Product> GetByIdAsync(int id);
        Task<List<Product>> GetAllAsync();
        Task<List<Product>> FilterAsync(string category, decimal? minPrice, decimal? maxPrice);
    }
}
