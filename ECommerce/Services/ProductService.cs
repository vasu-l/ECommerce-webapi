using ECommerce.Data.Models;
using ECommerce.Data.Models.DTO;
using ECommerce.Repository.Interfaces;
using ECommerce.Services.Interface;

namespace ECommerce.Services
{
    public class ProductService : IProductService
    {
        private readonly IunitOfWork _unit;

        public ProductService(IunitOfWork unit)
        {
            _unit = unit;
        }

        public async Task AddProduct(Product product)
        {
            await _unit.Products.AddAsync(product);

            await _unit.SaveChangesAsync();
        }

        public async Task UpdateProduct(int id, UpdateProductDto dto)
        {
            var product = await _unit.Products.GetByIdAsync(id);

            if (product == null)
            {
                throw new KeyNotFoundException("Product not found");
            }
            
            product.UpdateDetails(dto.Name, dto.Description, dto.Category, dto.ImageUrl);
            product.UpdatePrice(dto.Price);
            product.Updatestock(dto.Stock);

            await _unit.Products.UpdateAsync(product);

            await _unit.SaveChangesAsync();
        }

        public async Task DeleteProduct(int productId)
        {
            var product = await _unit.Products.GetByIdAsync(productId);

            await _unit.Products.DeleteAsync(product);

            await _unit.SaveChangesAsync();
        }

        public async Task<List<Product>> GetProducts(string category, decimal? min, decimal? max)
        {
            return await _unit.Products.FilterAsync(category, min, max);
        }

        public async Task<List<OwnedProduct>> GetOwnedProducts(int accountId)
        {
            return await _unit.OwnedProducts.GetByAccountAsync(accountId);
        }

        public async Task<List<OwnedProduct>> GetRecentProducts(int accountId)
        {
            return await _unit.OwnedProducts.GetRecentAsync(accountId);
        }
    }


}

