using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OuomarHouda_MVC.Models;
using OuomarHouda_MVC.Data;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace OuomarHouda_MVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher<UserViewModel> _passwordHasher;

        public AccountController(
            ApplicationDbContext context,
            IPasswordHasher<UserViewModel> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        // Displays the Login page
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // Displays the Register page
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // Receives and saves registration information
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check if the email already exists
            bool emailExists = await _context.Users
                .AnyAsync(u => u.Email == model.Email);

            if (emailExists)
            {
                ModelState.AddModelError("Email", "This email is already registered.");
                return View(model);
            }

            // Create a new user
            var user = new UserViewModel
            {
                Username = model.Username,
                Email = model.Email
            };

            // Hash the password
            user.PasswordHash = _passwordHasher.HashPassword(
                user, model.Password);

            // Save the user in SQL Server
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Content("Registration successful! Your account has been created.");
        }
        // Receives and verifies login information
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Find the user using their email
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == model.Email);

            if (user == null)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            // Verify the password
            var result = _passwordHasher.VerifyHashedPassword(
                user, user.PasswordHash, model.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError("", "Invalid email or password.");
                return View(model);
            }

            // Create claims for the authenticated user
             var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email)
            };

            // Create the user's identity
            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            // Create the authenticated user
            var principal = new ClaimsPrincipal(identity);

            // Create the authentication cookie
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            // Redirect to the Home page
            return RedirectToAction("Index", "Home");



        }
        // Logs out the current user
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction("Index", "Home");
        }
    }
}