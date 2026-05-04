using ECommerce.Data.Models;
using ECommerce.Data.Models.DTO;
using ECommerce.Repository.Interfaces;
using ECommerce.Services.Interface;

namespace ECommerce.Services
{
    public class ProductService : CrudBaseService<Product>, IProductService
    {
        private readonly IunitOfWork _unit;

        public ProductService(ICrudBaseRepository<Product> crudBaseRepository,IunitOfWork unit) : base(crudBaseRepository, unit)
        {
            _unit = unit;
        }

        public async Task AddProduct(Product product)
        {
            await AddAsync(product);

            
        }

        public async Task UpdateProduct(int id, UpdateProductDto dto)
        {
            var product = await GetByIdAsync(id);

            if (product == null)
            {
                throw new KeyNotFoundException("Product not found");
            }
            
            product.UpdateDetails(dto.Name, dto.Description, dto.Category, dto.ImageUrl);
            product.UpdatePrice(dto.Price);
            product.Updatestock(dto.Stock);

            await Update(product);

            
        }

        public async Task DeleteProduct(int productId)
        {
            var product = await GetByIdAsync(productId);

            await Delete(productId);

           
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

