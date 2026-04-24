using ECommerce.Services.Interface;
using Microsoft.EntityFrameworkCore.Storage;

namespace ECommerce.Repository.Interfaces
{
    public interface IunitOfWork
    {
        IUserRepository Users {  get; }
        IUserAccountRepository UsersAccount { get; }
        Task<int> SaveChangesAsync();
        IAccountRepository Accounts {  get; }
        IAddressRepository Address { get; }
        IProductRepository Products { get; }
        IOwnedProductRepository OwnedProducts { get; }
        ICartRepository Carts { get; }
        IWishlistRepository Wishlist { get; }
        IPaymentRepository Payments {  get; }
        Task SaveAsync(); //razorpay services
        Task<IDbContextTransaction> BeginTransactionAsync();
        ITransactionRepository Transactions {  get; }
        IAdminService AdminServices { get; }
        IAdminRoleRequestRepository AdminRoleRequests { get; }
        IXeroIntegrationRepository XeroIntegrations { get; }
      
    }
}
