using ECommerce.Data.Models;
using ECommerce.Data.Models.DTO;
using ECommerce.Repository.Interfaces;
using ECommerce.Services.Interface;

namespace ECommerce.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly IunitOfWork _unitOfWork;
        private readonly IXeroService _xeroService;
        private readonly ILogger<TransactionService> _logger;


        public TransactionService(IunitOfWork unitOfWork, IXeroService xeroService, ILogger<TransactionService> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _xeroService = xeroService;
        }

        public async Task Confirm(int id)
        {
            var txn = await _unitOfWork.Transactions.GetByIdAsync(id);
           
            if (txn == null)
                throw new KeyNotFoundException($"Transaction {id} not found.");
            
            txn.Confirm();
            await _unitOfWork.Transactions.Update(txn);
        }

        public async Task Process(int id)
        {
            var txn = await _unitOfWork.Transactions.GetByIdAsync(id);
            
            if (txn == null) 
                throw new KeyNotFoundException($"Transaction {id} not found.");
            
            txn.Process();
            
            await _unitOfWork.Transactions.Update(txn);
        }

        public async Task Ship(int id)
        {
            var txn = await _unitOfWork.Transactions.GetByIdAsync(id);
            if (txn == null) 
                throw new KeyNotFoundException($"Transaction {id} not found.");
            txn.Ship();
            await _unitOfWork.Transactions.Update(txn);
        }

        public async Task Deliver(int id)
        {
            var txn = await _unitOfWork.Transactions.GetByIdAsync(id);
            if (txn == null) 
                throw new KeyNotFoundException($"Transaction {id} not found.");
            txn.Deliver();
            await _unitOfWork.Transactions.Update(txn);
        }

        public async Task Cancel(int id)
        {
            var txn = await _unitOfWork.Transactions.GetByIdAsync(id);
            if (txn == null) throw new KeyNotFoundException($"Transaction {id} not found.");
            
            foreach(var item in txn.Items)
            {
                item.Product.IncreaseStock(item.Quantity);
            }
            
            
            txn.Cancel();
            await _unitOfWork.Transactions.Update(txn);
        }

        public async Task Refund(int id)
        {
            var txn = await _unitOfWork.Transactions.GetByIdAsync(id);
            if (txn == null) throw new KeyNotFoundException($"Transaction {id} not found.");
            txn.Refund();
            await _unitOfWork.Transactions.Update(txn);
        }

        public async Task<Transaction> GetById(int id)
        {
            var txn = await _unitOfWork.Transactions.GetByIdAsync(id);
            return txn ?? throw new KeyNotFoundException($"Transaction {id} not found.");
        }

        public async Task<List<Transaction>> GetTransactions(TransactionFilterDto filter)
        {
            return await _unitOfWork.Transactions.GetFilteredAsync(filter);
        }
        public async Task<int> CreateAsync(int accountId, int userId,int addressId)
        {
            var cartItems = await _unitOfWork.Carts.GetCartAsync(accountId);

            if (!cartItems.Any())
                throw new Exception("Cart is empty.");

            var total = cartItems.Sum(x => x.Product.Price * x.Quantity);

            // Step 1 — create transaction first
            var transaction = new Transaction(accountId, userId,addressId, total);
            await _unitOfWork.Transactions.AddAsync(transaction);
           

            // Step 2 — now add items using the real transaction.Id
            foreach (var item in cartItems)
            {
                transaction.AddItem(new TransactionItem(
                    transaction.Id,      // ← now we have the real Id
                    item.ProductId,
                    item.Quantity,
                    item.Product.Price
                ));
            }

            // Step 3 — clear cart
            await _unitOfWork.Carts.ClearCartAsync(accountId);

            
            return transaction.Id;
        }

        public async Task ProcessCashPayment(int transactionId)
        {
            var transaction = await _unitOfWork.Transactions.GetByIdAsync(transactionId);

            if (transaction == null)
                throw new Exception("Transaction not found");

            var user = await _unitOfWork.Users.GetByIdAsync(transaction.UserId);

            // Create Payment record
            var payment = new Payment(
                transaction.AccountId,
                transaction.UserId,
                transaction.TotalAmount,
                "Cash",
                Guid.NewGuid().ToString()
            );

            payment.MarkSuccess("CASH-" + transactionId);
            payment.SetTransactionId(transaction.Id);

            await _unitOfWork.Payments.AddAsync(payment);
           

            try
            {
                var invoiceId = await _xeroService.CreateInvoiceAndMarkAsPaid(
                    transaction,
                    user.Email,
                    transaction.TotalAmount,
                    "Cash Payment"
                );

                payment.SetXeroInvoice(invoiceId);

                await _unitOfWork.Payments.Update(payment);
              
            }

            catch (Exception ex)
            {
                _logger.LogError(ex, "Cash payment Xero sync failed for TransactionId: {Id}", transactionId);
            }

            // Confirm transaction
            transaction.Confirm();
           

            await _unitOfWork.Transactions.Update(transaction);
        }
    }
}
