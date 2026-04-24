using ECommerce.Data.Models.DTO;
using ECommerce.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/transaction")]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService _service;

        public TransactionController(ITransactionService service)
        {
            _service = service;
        }

        [HttpPost("confirm/{id}")]
        public async Task<IActionResult> Confirm(int id)
        {
            await _service.Confirm(id);
            return Ok("Confirmed");
        }

        [HttpPost("process/{id}")]
        public async Task<IActionResult> Process(int id)
        {
            await _service.Process(id);
            return Ok("Processing");
        }

        [HttpPost("ship/{id}")]
        public async Task<IActionResult> Ship(int id)
        {
            await _service.Ship(id);
            return Ok("Shipped");
        }

        [HttpPost("deliver/{id}")]
        public async Task<IActionResult> Deliver(int id)
        {
            await _service.Deliver(id);
            return Ok("Delivered");
        }

        [HttpPost("cancel/{id}")]
        public async Task<IActionResult> Cancel(int id)
        {
            await _service.Cancel(id);
            return Ok("Cancelled");
        }

        [HttpPost("refund/{id}")]
        public async Task<IActionResult> Refund(int id)
        {
            await _service.Refund(id);
            return Ok("Refunded");
        }

        [HttpGet]
        public async Task<IActionResult> GetTransactions([FromQuery] TransactionFilterDto filter)
        {
            var result = await _service.GetTransactions(filter);
            return Ok(result);
        }

    }
}
