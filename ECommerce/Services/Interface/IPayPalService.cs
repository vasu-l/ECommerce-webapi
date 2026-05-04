using ECommerce.Data.Models.DTO;

namespace ECommerce.Services.Interface
{
    public interface IPayPalService
    {
        Task<PayPalOrderResponse> CreateOrder(int accountId,int userId);
        Task ConfirmPayment(string orderId);
        Task RetryPayment(string orderId);

    }
}
