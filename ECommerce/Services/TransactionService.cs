using ECommerce.Data.Models;
using ECommerce.Data.Models.DTO;
using ECommerce.Repository.Interfaces;
using ECommerce.Services.Interface;

namespace ECommerce.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly IunitOfWork _unitOfWork;
        
        public TransactionService(IunitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task Confirm(int id)
        {
            var txn = await _unitOfWork.Transactions.GetByIdAsync(id);
            if (txn == null) throw new KeyNotFoundException($"Transaction {id} not found.");
            txn.Confirm();
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Process(int id)
        {
            var txn = await _unitOfWork.Transactions.GetByIdAsync(id);
            if (txn == null) throw new KeyNotFoundException($"Transaction {id} not found.");
            txn.Process();
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Ship(int id)
        {
            var txn = await _unitOfWork.Transactions.GetByIdAsync(id);
            if (txn == null) throw new KeyNotFoundException($"Transaction {id} not found.");
            txn.Ship();
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Deliver(int id)
        {
            var txn = await _unitOfWork.Transactions.GetByIdAsync(id);
            if (txn == null) throw new KeyNotFoundException($"Transaction {id} not found.");
            txn.Deliver();
            await _unitOfWork.SaveChangesAsync();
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
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Refund(int id)
        {
            var txn = await _unitOfWork.Transactions.GetByIdAsync(id);
            if (txn == null) throw new KeyNotFoundException($"Transaction {id} not found.");
            txn.Refund();
            await _unitOfWork.SaveChangesAsync();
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
            await _unitOfWork.SaveChangesAsync();  // ← save to get transaction.Id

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

            await _unitOfWork.SaveChangesAsync();

            return transaction.Id;
        }
    }
}
