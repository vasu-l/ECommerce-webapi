using ECommerce.Data.Models.DTO;
using ECommerce.Repository.Interfaces;
using ECommerce.Services.Interface;

namespace ECommerce.Services
{
    public class UserService : IUserService
    {
        private readonly IunitOfWork _unit;

        public UserService(IunitOfWork unit)
        {
            _unit = unit;
        }

        public async Task ChangePassword(int userId, ChangePasswordRequest request)
        {
            var user = await _unit.Users.GetByIdAsync(userId);

            if (user == null)
                throw new Exception("User not found");

            if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.Password))
                throw new Exception("Current password is incorrect");

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
            user.UpdatePassword(hashedPassword);

            _unit.Users.Update(user);
            await _unit.SaveChangesAsync();
        }
    }
}