using ECommerce.Data;
using ECommerce.Data.Models;
using ECommerce.Repository.Interfaces;
using ECommerce.Services.Interface;
using Microsoft.EntityFrameworkCore.Storage;

namespace ECommerce.Repository
{
    public class UnitOfWork : IunitOfWork
    {
        private readonly AppDbContext _context;

        public IUserAccountRepository UsersAccount { get; }
        public IUserRepository Users { get; }
        public IAccountRepository Accounts { get; }
        public IAddressRepository Address { get; } 
        public IProductRepository Products { get; }
        public IOwnedProductRepository OwnedProducts { get; }
        public IWishlistRepository Wishlist { get; }
        public ICartRepository Carts { get; }
        public IPaymentRepository Payments {  get; }
        public ITransactionRepository Transactions {  get; }
        public IAdminService AdminServices {  get; }
        public IAdminRoleRequestRepository AdminRoleRequests { get; }
        public IXeroIntegrationRepository XeroIntegrations { get; }
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Address = new AddressRepository(context);
            UsersAccount = new UserAccountRepository(context);
            Accounts = new AccountRepository(context);
            Users = new UserRepository(context);
            Products = new ProductRepository(context);
            OwnedProducts = new OwnedProductRepository(context);
            Carts = new CartRepository(context);
            Wishlist = new WishlistRepository(context);
            Payments = new PaymentRepository(context);
            Transactions = new TransactionRepository(context);
            AdminRoleRequests = new AdminRoleRequestRepository(context);
            XeroIntegrations = new XeroIntegrationRepository(context);
        }
        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _context.Database.BeginTransactionAsync();
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

       
       

            
    }
}
