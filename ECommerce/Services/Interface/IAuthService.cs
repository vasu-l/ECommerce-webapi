using ECommerce.Data.Models.DTO;
using ECommerce.Data.Models;

namespace ECommerce.Services.Interface
{
    public interface IAuthService
    {
        Task<string> Register(RegisterRequest request);
        Task<string> Login(LoginDto login);
    }
}
