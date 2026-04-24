using ECommerce.Data.Models;
using ECommerce.Data.Models.DTO;
using ECommerce.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/product")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Add(Product product)
        {
            await _service.AddProduct(product);

            return Ok("Added");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto)
        {
            await _service.UpdateProduct(id, dto);

            return Ok("Updated");
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteProduct(id);

            return Ok("Deleted");
        }

        [HttpGet]
        public async Task<IActionResult> Get(string category, decimal? min, decimal? max)
        {
            var data = await _service.GetProducts(category, min, max);

            return Ok(data);
        }

        [HttpGet("owned")]
        public async Task<IActionResult> Owned(int accountId)
        {
            var data = await _service.GetOwnedProducts(accountId);

            return Ok(data);
        }

        [HttpGet("recent")]
        public async Task<IActionResult> Recent(int accountId)
        {
            var data = await _service.GetRecentProducts(accountId);

            return Ok(data);
        }
    }


}

