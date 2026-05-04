using ECommerce.Data.Models.DTO;
using ECommerce.Services;
using ECommerce.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Controllers
{
    [ApiController]
    [Route("api/transaction")]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }

        [HttpPost("confirm/{id}")]
        public async Task<IActionResult> Confirm(int id)
        {
            await _transactionService.Confirm(id);
            return Ok("Confirmed");
        }

        [HttpPost("process/{id}")]
        public async Task<IActionResult> Process(int id)
        {
            await _transactionService.Process(id);
            return Ok("Processing");
        }

        [HttpPost("ship/{id}")]
        public async Task<IActionResult> Ship(int id)
        {
            await _transactionService.Ship(id);
            return Ok("Shipped");
        }

        [HttpPost("deliver/{id}")]
        public async Task<IActionResult> Deliver(int id)
        {
            await _transactionService.Deliver(id);
            return Ok("Delivered");
        }

        [HttpPost("cancel/{id}")]
        public async Task<IActionResult> Cancel(int id)
        {
            await _transactionService.Cancel(id);
            return Ok("Cancelled");
        }

        [HttpPost("refund/{id}")]
        public async Task<IActionResult> Refund(int id)
        {
            await _transactionService.Refund(id);
            return Ok("Refunded");
        }

        [HttpGet]
        public async Task<IActionResult> GetTransactions([FromQuery] TransactionFilterDto filter)
        {
            var result = await _transactionService.GetTransactions(filter);
            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(int accountId, int userId, int addressId)
        {
            var transactionId = await _transactionService.CreateAsync(accountId, userId, addressId);

            return Ok(new
            {
                TransactionId = transactionId,
                Message = "Transaction created successfully"
            });
        }

        [HttpPost("cash/{transactionId}")]
        public async Task<IActionResult> CashPayment(int transactionId)
        {
            await _transactionService.ProcessCashPayment(transactionId);
            return Ok("Cash payment completed and invoice marked as paid");
        }
    }
}
