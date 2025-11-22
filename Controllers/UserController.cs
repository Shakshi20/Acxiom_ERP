using ACXIOM_ERP_SHAKSHI.Data;
using ACXIOM_ERP_SHAKSHI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace ACXIOM_ERP_SHAKSHI.Controllers
{
    public class UserController : Controller
    {
        private readonly AppDbContext _context;
        public UserController(AppDbContext context)
        {
            _context = context;
        }

        // ---------------- REGISTER GET ----------------
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // ---------------- REGISTER POST ----------------
        [HttpPost]
        public IActionResult Register([Bind("Name,Email,Password,Role")] User user)
        {
            if (ModelState.IsValid)
            {
                _context.Users.Add(user);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "Registration successful!";
                return RedirectToAction("Login"); // Redirects to Login page
            }
            TempData["ErrorMessage"] = "Registration failed. Try again.";
            return View(user); // Return same view with model
        }

        // ---------------- LOGIN GET ----------------
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // ---------------- LOGIN POST ----------------
        [HttpPost]
        public IActionResult Login(string Email, string Password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == Email && u.Password == Password);
            if (user != null)
            {
                // Store user role to check access in dashboard
                TempData["UserRole"] = user.Role;
                TempData["UserName"] = user.Name;

                // Success alert
                TempData["SuccessMessage"] = $"Welcome, {user.Name}!";

                // Redirect to Dashboard
                return RedirectToAction("Index", "Dashboard");
            }

            // Invalid login
            TempData["ErrorMessage"] = "Invalid email or password!";
            return View();
        }

    }
}
