using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using MVCAuthenticationDemo.Services.Interfaces;
using MVCAuthenticationDemo.Services.ServiceLayer;
using MVCAuthenticationDemo.ViewModels;
using System.Security.Claims;

namespace MVCAuthenticationDemo.Controllers
{
    public class AccountController : Controller
    {


        private readonly UserInterface _userservice;
        private readonly IWebHostEnvironment _environment; //image related
        private readonly ILogger<AccountController> _logger; //serilogg

        public AccountController(UserInterface userservice, IWebHostEnvironment environment, ILogger<AccountController> logger)
        {
            _userservice = userservice;
            _environment = environment;
            _logger = logger;
        }

        [HttpGet]  //GET Register This doesn't save any data. Its only job is to display the registration page.
        public IActionResult Register()
        {
            _logger.LogInformation("Register page opened.");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel registerViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(registerViewModel);
            }

            string? imageName = null;

            if (registerViewModel.ProfileImage != null)
            {
                imageName = Guid.NewGuid().ToString() +
                            Path.GetExtension(registerViewModel.ProfileImage.FileName);

                string folder = Path.Combine(_environment.WebRootPath, "ProfileImages");

                if (!Directory.Exists(folder))
                {
                    Directory.CreateDirectory(folder);
                }

                string path = Path.Combine(folder, imageName);

                using (FileStream stream = new FileStream(path, FileMode.Create))
                {
                    await registerViewModel.ProfileImage.CopyToAsync(stream);
                }
            }

            bool user = await _userservice.RegisterUser(registerViewModel, imageName);

            if (!user)
            {
                ModelState.AddModelError("", "Email already exists");
                return View(registerViewModel);
            }

            TempData["Success"] = "Registration Successful";

            return RedirectToAction("Login");
        }

        //public async Task<IActionResult> Register(RegisterViewModel registerViewModel)
        //{
        //    var x = 1;
        //    try
        //    {
        //        if (!ModelState.IsValid)
        //        {
        //            foreach (var item in ModelState)
        //            {
        //                Console.WriteLine($"Field: {item.Key}");

        //                foreach (var error in item.Value.Errors)
        //                {
        //                    Console.WriteLine($"Error: {error.ErrorMessage}");
        //                }
        //            }
        //            _logger.LogWarning("Registration validation failed.");

        //            return View(registerViewModel);
        //        }

        //        string? imageName = null;

        //        if (registerViewModel.ProfileImage != null)
        //        {
        //            imageName = Guid.NewGuid().ToString() + Path.GetExtension(registerViewModel.ProfileImage.FileName);

        //            string folder = Path.Combine(_environment.WebRootPath, "ProfileImages");

        //            if (!Directory.Exists(folder))
        //            {
        //                Directory.CreateDirectory(folder);
        //            }

        //            string path = Path.Combine(folder, imageName);

        //            using (FileStream stream = new FileStream(path, FileMode.Create))
        //            {
        //                await registerViewModel.ProfileImage.CopyToAsync(stream);
        //            }

        //            _logger.LogInformation("Profile image uploaded for Email : {Email}",  registerViewModel.Email);
        //        }

        //        bool user = await _userservice.RegisterUser(registerViewModel, imageName);

        //        if (!user)
        //        {
        //            _logger.LogWarning( "Registration failed. Email already exists : {Email}", registerViewModel.Email);

        //            ModelState.AddModelError("", "Email Already Exists");

        //            return View(registerViewModel);
        //        }

        //        _logger.LogInformation( "New user registered successfully. Email : {Email}", registerViewModel.Email);

        //        TempData["Success"] = "Registration Successful."; //after registration get Success,it show this message while redirect to login page 

        //        return RedirectToAction("Login");
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Exception occurred while registering user.");

        //        ModelState.AddModelError("", "Something went wrong.");

        //        return View(registerViewModel);
        //    }
        //}


        //login

        [HttpGet]
        public IActionResult Login()
        {
            _logger.LogInformation("Login page opened.");
            return View();
        }

        //post and get name should same 


        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginViewModel)
        {
      
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Login validation failed.");

                    return View(loginViewModel);
                }

                var userlogin = await _userservice.LoginUser(loginViewModel);

                if (userlogin == null)
                {
                    _logger.LogWarning( "Invalid Login Attempt. Email : {Email}",loginViewModel.Email);

                    ModelState.AddModelError("", "Invalid Email or Password.");

                    return View(loginViewModel);
                }

                List<Claim> claims = new List<Claim>()
                {
                    new Claim(ClaimTypes.Name, userlogin.Name),
                    new Claim(ClaimTypes.Email, userlogin.Email),
                    new Claim(ClaimTypes.Role, userlogin.Role),
                    new Claim("ProfileImage", userlogin.ProfileImage ?? "")
                };

                ClaimsIdentity identity =
                    new ClaimsIdentity(claims,CookieAuthenticationDefaults.AuthenticationScheme);

                ClaimsPrincipal principal =new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                _logger.LogInformation( "User Logged In Successfully. Email : {Email}", userlogin.Email);

                return RedirectToAction("UserProfile");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception occurred during Login.");

                ModelState.AddModelError("", "Something went wrong.");

                return View(loginViewModel);
            }
        }


        [Authorize]
        [HttpGet]
        public IActionResult UserProfile()
        {
            var userprofileinfo = new UserProfileViewModel
            {
                Name = User.Identity?.Name,
                Email = User.FindFirst(ClaimTypes.Email)?.Value,
                Role = User.FindFirst(ClaimTypes.Role)?.Value,
                ProfileImage =  User.FindFirst("ProfileImage")?.Value

            };
            return View(userprofileinfo);
        }

        public async Task<IActionResult> Logout()
        {
            _logger.LogInformation(  "User Logged Out. Email : {Email}", User.FindFirst(ClaimTypes.Email)?.Value);
            await HttpContext.SignOutAsync( CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }

        public IActionResult AccessDenied()
        {
            _logger.LogWarning("Access Denied.");
            return View();  //defined this method related things in prgm.cs
        }
    }
}
