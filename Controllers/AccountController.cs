using CourierTrackingSystem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Linq;

namespace CourierTrackingSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly CourierTrackingDbContext _context;

        public AccountController(CourierTrackingDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string password)
        {
            // Try to log in as Staff/Admin first
            var staffUser = _context.Staff.FirstOrDefault(s => s.Email == email && s.IsActive);

            if (staffUser != null)
            {
                bool passwordMatches = false;

                // Check if password is hashed (starts with $2a$ / $2b$ / $2y$)
                if (!string.IsNullOrEmpty(staffUser.PasswordHash) &&
                    (staffUser.PasswordHash.StartsWith("$2a$") ||
                     staffUser.PasswordHash.StartsWith("$2b$") ||
                     staffUser.PasswordHash.StartsWith("$2y$")))
                {
                    passwordMatches = BCrypt.Net.BCrypt.Verify(password, staffUser.PasswordHash);
                }
                else
                {
                    // Fallback: compare plain-text password for old accounts
                    passwordMatches = staffUser.PasswordHash == password;
                }

                if (!passwordMatches)
                {
                    ViewBag.Error = "Invalid email or password.";
                    return View();
                }

                // Set session
                var role = _context.Roles.FirstOrDefault(r => r.RoleId == staffUser.RoleId)?.RoleName ?? "Staff";
                HttpContext.Session.SetInt32("StaffId", staffUser.StaffId);
                HttpContext.Session.SetString("UserEmail", staffUser.Email);
                HttpContext.Session.SetString("UserRole", role);
                HttpContext.Session.SetString("UserName", staffUser.FullName);

                if (role == "Admin")
                    return RedirectToAction("Index", "Admin");
                else
                    return RedirectToAction("Index", "Staff");
            }

            // Try to log in as Customer
            var customer = _context.Customers.FirstOrDefault(c => c.Email == email);
            if (customer != null)
            {
                bool passwordMatches = false;

                if (!string.IsNullOrEmpty(customer.PasswordHash) &&
                    (customer.PasswordHash.StartsWith("$2a$") ||
                     customer.PasswordHash.StartsWith("$2b$") ||
                     customer.PasswordHash.StartsWith("$2y$")))
                {
                    passwordMatches = BCrypt.Net.BCrypt.Verify(password, customer.PasswordHash);
                }
                else
                {
                    passwordMatches = customer.PasswordHash == password;
                }

                if (!passwordMatches)
                {
                    ViewBag.Error = "Invalid email or password.";
                    return View();
                }

                HttpContext.Session.SetInt32("CustomerId", customer.CustomerId);
                HttpContext.Session.SetString("UserEmail", customer.Email);
                HttpContext.Session.SetString("UserRole", "Customer");
                HttpContext.Session.SetString("UserName", customer.FullName);

                return RedirectToAction("MyParcels", "Customer");
            }

            ViewBag.Error = "Invalid email or password.";
            return View();
        }



        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(Customer customer)
        {
            // Server-side validation
            if (!ModelState.IsValid)
            {
                // Collect all errors to display in the view
                var errors = ModelState.Values
                                .SelectMany(v => v.Errors)
                                .Select(e => e.ErrorMessage)
                                .ToList();

                ViewBag.Error = string.Join("<br/>", errors);
                return View(customer);
            }

            // Check if email already exists
            if (_context.Customers.Any(c => c.Email == customer.Email))
            {
                ViewBag.Error = "Email is already registered.";
                return View(customer);
            }

            // Hash password (currently plain text for demo purposes)
            customer.PasswordHash = customer.PasswordHash;
            customer.CreatedAt = DateTime.Now;

            _context.Customers.Add(customer);
            _context.SaveChanges();

            ViewBag.Success = "Registration successful! You can now log in.";
            return RedirectToAction("Login");
        }


        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
