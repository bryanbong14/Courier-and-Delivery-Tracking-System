using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CourierTrackingSystem.Models;
using System.Linq;

namespace CourierTrackingSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly CourierTrackingDbContext _context;

        public HomeController(CourierTrackingDbContext context)
        {
            _context = context;
        }

        // Main homepage
        public IActionResult Index()
        {
            var staffId = HttpContext.Session.GetInt32("StaffId");
            var roleName = HttpContext.Session.GetString("UserRole"); // Use role name stored at login

            if (staffId != null)
            {
                // Redirect based on role
                if (roleName == "Admin")
                    return RedirectToAction("Index", "Admin");
                else if (roleName == "Staff")
                    return RedirectToAction("Index", "Staff");
            }

            // Only customers (or non-logged-in users) can see the main homepage
            return View();
        }






        //  Track parcel page
        [HttpGet]
        public IActionResult TrackParcel(string trackingNumber)
        {
            // ?? User just opened the page (no search yet)
            if (string.IsNullOrEmpty(trackingNumber))
            {
                ViewBag.HasSearched = false;
                return View();
            }

            // ?? User entered a tracking number
            ViewBag.HasSearched = true;

            var parcel = _context.Parcels
                .Include(p => p.ParcelStatusUpdates)
                .FirstOrDefault(p => p.TrackingNumber == trackingNumber);

            if (parcel == null)
            {
                ViewBag.Error = "No parcel found. Please check your tracking number or try again.";
                return View();
            }

            return View(parcel);
        }

    }
}

