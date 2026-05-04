using ECommerce.Data.Models;

namespace ECommerce.Repository.Interfaces
{
    public interface IProductRepository : ICrudBaseRepository<Product>
    {
        Task<List<Product>> FilterAsync(string category, decimal? minPrice, decimal? maxPrice);
    }
}
