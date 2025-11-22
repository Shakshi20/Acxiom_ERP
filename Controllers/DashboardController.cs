using ACXIOM_ERP_SHAKSHI.Data;
using ACXIOM_ERP_SHAKSHI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace ACXIOM_ERP_SHAKSHI.Controllers
{
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;
        public DashboardController(AppDbContext context) { _context = context; }

        public IActionResult Index() => View();

        public IActionResult Employees()
        {
            var employees = _context.Users.Where(u => u.Role == "Employee").ToList();
            return View(employees);
        }

        public IActionResult Customers()
        {
            var customers = _context.Users.Where(u => u.Role == "Customer").ToList();
            return View(customers);
        }

        // GET Edit
        public IActionResult Edit(int id)
        {
            if (!IsEmployee())
                return RedirectWithError("Employees", "Access denied!");

            var user = _context.Users.Find(id);
            if (user == null) return NotFound();
            return View(user);
        }

        // POST Edit
        [HttpPost]
        public IActionResult Edit(User model)
        {
            if (!IsEmployee())
                return RedirectWithError("Employees", "Access denied!");

            var user = _context.Users.Find(model.Id);
            if (user == null) return NotFound();

            user.Name = model.Name;
            user.Email = model.Email;
            user.Role = model.Role;
            _context.SaveChanges();

            TempData["SuccessMessage"] = "User updated successfully!";
            return RedirectToAction("Employees");
        }

        // Delete POST
        [HttpPost]
        public IActionResult Delete(int id)
        {
            if (!IsEmployee())
                return RedirectWithError("Employees", "Access denied!");

            var user = _context.Users.Find(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
                TempData["SuccessMessage"] = "User deleted successfully!";
            }
            return RedirectToAction("Employees");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult Reports()
        {
            var roleData = _context.Users
                            .GroupBy(u => u.Role)
                            .Select(g => new RoleReport
                            {
                                Role = g.Key,
                                Count = g.Count()
                            })
                            .ToList();

            return View(roleData);
        }

        // GET Settings page
        public IActionResult Settings()
        {
            var user = GetCurrentUser();
            if (user == null) return RedirectToAction("Index", "Home");

            return View(user);
        }

        // POST Settings update
        [HttpPost]
        public IActionResult Settings(User model)
        {
            var user = GetCurrentUser();
            if (user == null) return RedirectToAction("Index", "Home");

            user.Name = model.Name;
            user.Email = model.Email;

            if (!string.IsNullOrEmpty(model.Password))
            {
                user.Password = model.Password; // hash in real app
            }

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Settings updated successfully!";
            return RedirectToAction("Settings");
        }

        // ---------------- Helper Methods ----------------

        private User GetCurrentUser()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return null;
            return _context.Users.Find(userId);
        }

        private bool IsEmployee()
        {
            var role = HttpContext.Session.GetString("UserRole");
            return role == "Employee";
        }

        private IActionResult RedirectWithError(string action, string message)
        {
            TempData["ErrorMessage"] = message;
            return RedirectToAction(action);
        }
    }
}
