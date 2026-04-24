using ECommerce.Data.Models.DTO;

namespace ECommerce.Services.Interface
{
    public interface IUserService
    {
        Task ChangePassword(int userId, ChangePasswordRequest request);
    }
}
