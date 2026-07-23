using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MVCAuthenticationDemo.Data;
using MVCAuthenticationDemo.Models;
using MVCAuthenticationDemo.Services.Interfaces;
using MVCAuthenticationDemo.ViewModels;

namespace MVCAuthenticationDemo.Services.ServiceLayer
{
    public class UserService : UserInterface
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<UserService> _logger;

        public UserService( ApplicationDbContext context,ILogger<UserService> logger)
        {
            _context = context;
            _logger = logger;
        }

       

        public async Task<User?> LoginUser(LoginViewModel loginViewModel)
        {
            var userlogin = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == loginViewModel.Email);

            if (userlogin == null)
            {
                _logger.LogWarning(  "Login failed. Email not found : {Email}",loginViewModel.Email);

                return null;
            }

            bool isPasswordCorrect =
                BCrypt.Net.BCrypt.Verify(
                    loginViewModel.Password,
                    userlogin.PasswordHash);

            if (!isPasswordCorrect)
            {
                _logger.LogWarning("Incorrect password for Email : {Email}", loginViewModel.Email);

                return null;
            }

            _logger.LogInformation("User credentials verified successfully. Email : {Email}", userlogin.Email);

            return userlogin;
        }


        public async Task<bool> RegisterUser( RegisterViewModel registerViewModel,string? imageName)
        {
            var alreadyexist = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == registerViewModel.Email);

            if (alreadyexist != null)
            {
                _logger.LogWarning( "Registration failed. Email already exists : {Email}", registerViewModel.Email);

                return false;
            }

            var new_user = new User
            {
                Name = registerViewModel.Name,
                Email = registerViewModel.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerViewModel.Password),
                Role = "User",
                ProfileImage = imageName
            };

            _context.Users.Add(new_user);

            await _context.SaveChangesAsync();

            _logger.LogInformation(  "New user saved into database. Email : {Email}",new_user.Email);

            return true;
        }
    }
}