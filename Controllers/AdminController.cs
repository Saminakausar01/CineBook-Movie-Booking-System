
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using System.Security.Cryptography;
using System.Security.Claims;
using System.Text;
using CineBook.Data;
using CineBook.Models;

namespace CineBook.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        // Password Hash
        private static string HashPassword(string password)
        {
            using var sha = SHA256.Create();

            byte[] bytes = sha.ComputeHash(
                Encoding.UTF8.GetBytes(password));

            return Convert.ToBase64String(bytes);
        }

        // REGISTER PAGE
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // REGISTER ADMIN
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            Admin model, string? password)
        {
            if (string.IsNullOrWhiteSpace(model.Email) ||
                string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Email and password are required.";
                return View(model);
            }

            model.Email = model.Email.Trim();

            bool exists = await _context.Admins
                .AnyAsync(a => a.Email == model.Email);

            if (exists)
            {
                ViewBag.Error = "This email is already registered.";
                return View(model);
            }

            model.PasswordHash = HashPassword(password);

            _context.Admins.Add(model);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Registration successful. Please login.";

            return RedirectToAction(nameof(Login));
        }

        // LOGIN PAGE
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // LOGIN ADMIN
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            string? email, string? password)
        {
            email = (email ?? "").Trim();
            password ??= "";

            var admin = await _context.Admins
                .FirstOrDefaultAsync(a => a.Email == email);

            if (admin == null ||
                string.IsNullOrEmpty(admin.PasswordHash) ||
                (admin.PasswordHash != HashPassword(password) &&
                 admin.PasswordHash != password))
            {
                ViewBag.Error = "Invalid email or password.";
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, admin.Email),
                new Claim(ClaimTypes.Role, "Admin")
            };

            var identity = new ClaimsIdentity(
                claims, "AdminCookie");

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                "AdminCookie", principal);

            HttpContext.Session.SetString(
                "AdminEmail", admin.Email);

            TempData["Success"] = "Admin login successful!";

            return RedirectToAction("Index", "Home");
        }
        // ADMIN DASHBOARD
        public IActionResult Dashboard()
        {
            if (string.IsNullOrEmpty(
                HttpContext.Session.GetString("AdminEmail")))
            {
                return RedirectToAction(nameof(Login));
            }

            return View();
        }

        // LOGOUT ADMIN
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("AdminCookie");

            HttpContext.Session.Clear();

            return RedirectToAction(nameof(Login));
        }
    }
}
