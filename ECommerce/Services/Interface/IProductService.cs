using ECommerce.Data.Models;
using ECommerce.Data.Models.DTO;

namespace ECommerce.Services.Interface
{
    public interface IProductService
    {
        // Admin
        Task AddProduct(Product product);
        Task UpdateProduct(int id, UpdateProductDto dto);
        Task DeleteProduct(int productId);

        // User
        Task<List<Product>> GetProducts(string category, decimal? min, decimal? max);
        Task<List<OwnedProduct>> GetOwnedProducts(int accountId);
        Task<List<OwnedProduct>> GetRecentProducts(int accountId);
    }
}
