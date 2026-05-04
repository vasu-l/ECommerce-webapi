using ECommerce.Data.Models;
using ECommerce.Helpers;
using ECommerce.Data;
using BCrypt.Net;
using ECommerce.Services.Interface;
using Org.BouncyCastle.Bcpg;
using ECommerce.Repository.Interfaces;
using ECommerce.Data.Models.DTO;
using ECommerce.Data.Models.Enums;

namespace ECommerce.Services
{
    public class AuthService : IAuthService
    {
        private readonly IunitOfWork _unit;
        private readonly IJwtService _jwtService;
        private readonly IXeroService _xeroService;
        private readonly ILogger<AuthService> _logger;

        public AuthService(IunitOfWork unit, IJwtService jwtService, IXeroService xeroService, ILogger<AuthService> logger)
        {
            _unit = unit;
            _jwtService = jwtService;
            _xeroService = xeroService;
            _logger = logger;
        }

        public async Task<string> Register(RegisterRequest request)
        {
            var existing = await _unit.Users.GetByEmailAsync(request.Email);

            if (existing != null)
            {
                throw new Exception("User Already exists");
            }

            var hash = BCrypt.Net.BCrypt.HashPassword(request.Password);

            var user = new User(request.Email, request.AccountName, hash, request.PhoneNumber);

            await _unit.Users.AddAsync(user);
            

            var account = new Account(request.AccountName,user.Id);

            await _unit.Accounts.AddAsync(account);
            

            var role = request.Role == AccountRole.Owner ? AccountRole.Owner : AccountRole.User;

            if (request.Role != AccountRole.User && request.Role != AccountRole.Owner)
            {
                throw new Exception("Only User or Owner allowed during signup");
            }

            var userAccount = new UserAccount(user.Id, account.Id, role);
            await _unit.UsersAccount.AddAsync(userAccount);

            var cart = new Cart(account.Id);
            await _unit.Carts.CreateCartAsync(cart);

            

            try
            {
                var xeroContactId = await _xeroService.CreateOrGetContactAsync(
                    request.AccountName,
                    request.Email,
                    request.PhoneNumber
                    );

                user.UpdateXeroContactId(xeroContactId);
                await _unit.Users.Update(user);
            }

            catch (Exception ex) 
            {
                _logger.LogError(ex, "Xero contact creation failed for user {Email}", request.Email);
            }


            return "User registered Successfully";
               

        }

        public async Task<string> Login(LoginDto login)
        {
            var user = await _unit.Users.GetByEmailAsync(login.Email);

            if(user == null || !user.IsActive || user.Email != login.Email)
            {
                throw new Exception("Invalid user");
            }

            if (!BCrypt.Net.BCrypt.Verify(login.Password, user.Password))
            {
                throw new Exception("Invalid password");
            }

            if (user.Role == PlatformRole.Admin)
            {
                return _jwtService.GenerateToken(user, 0, AccountRole.Owner);
            }
            var userAccount = user.UserAccounts.FirstOrDefault();

            if(userAccount == null)
            {
                throw new Exception("Account not found");
            }

            return _jwtService.GenerateToken(user, userAccount.AccountId, userAccount.Role);
        }

    }
}
