using MVCAuthenticationDemo.Models;
using MVCAuthenticationDemo.ViewModels;

namespace MVCAuthenticationDemo.Services.Interfaces
{
    public interface UserInterface
    {
        Task<bool> RegisterUser(RegisterViewModel registerViewModel, string? imageName);
        Task<User?> LoginUser(LoginViewModel loginViewModel);
    }
}
