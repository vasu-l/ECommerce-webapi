using ECommerce.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/cart")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _service;

        public CartController(ICartService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Add(int accountId, int productId, int qty)
        {
            await _service.AddToCart(accountId, productId, qty);
            return Ok();
        }

        [HttpGet]
        public async Task<IActionResult> Get(int accountId)
        {
            return Ok(await _service.GetCart(accountId));
        }

        [HttpPut]
        public async Task<IActionResult> UpdateQuantity(int accountId, int productId, int quantity)
        {
            await _service.UpdateQuantity(accountId, productId, quantity);
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> Remove(int accountId, int productId)
        {
            await _service.RemoveFromCart(accountId, productId);
            return NoContent();
        }

        [HttpGet("total")]
        public async Task<IActionResult> GetTotal(int accountId)
        {
            var total = await _service.GetTotal(accountId);
            return Ok(total);
        }
    }
}