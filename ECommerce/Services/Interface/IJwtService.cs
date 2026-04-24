using ECommerce.Data.Models;
using ECommerce.Data.Models.Enums;

namespace ECommerce.Services.Interface
{
    public interface IJwtService
    {
        string GenerateToken(User user,int accountId, AccountRole accountRole);
    }
}
