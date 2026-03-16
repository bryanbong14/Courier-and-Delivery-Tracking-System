using CourierTrackingSystem.Models;
using CourierTrackingSystem.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;


namespace CourierTrackingSystem.Controllers
{
    public class CustomerController : Controller
    {
        private readonly CourierTrackingDbContext _context;

        public CustomerController(CourierTrackingDbContext context)
        {
            _context = context;
        }

        // SendParcel GET
        [HttpGet]
        public IActionResult SendParcel()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Customer")
                return RedirectToAction("Login", "Account");

            // Pre-fill sender info from session
            var model = new SendParcelViewModel
            {
                SenderName = HttpContext.Session.GetString("UserName") ?? "",
                SenderEmail = HttpContext.Session.GetString("UserEmail") ?? ""
            };

            return View(model);
        }


        // SendParcel POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SendParcel(SendParcelViewModel model)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Customer")
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var customerEmail = HttpContext.Session.GetString("UserEmail");
            var customer = _context.Customers.FirstOrDefault(c => c.Email == customerEmail);
            if (customer == null)
                return RedirectToAction("Login", "Account");

            // Map ViewModel to Parcel
            var parcel = new Parcel
            {
                CustomerId = customer.CustomerId,
                CreatedAt = DateTime.Now,
                CurrentStatus = "Pending Pickup",
                SenderName = customer.FullName,
                SenderEmail = customer.Email,
                SenderAddress = model.SenderAddress,
                ReceiverName = model.ReceiverName,
                ReceiverEmail = model.ReceiverEmail,
                ReceiverAddress = model.ReceiverAddress,
                ReceiverCity = model.ReceiverCity,
                ReceiverPhone = model.ReceiverPhone,
                Weight = (decimal?)model.Weight,
                Description = model.Description,
                
            };

            // ✅ Sequential tracking number logic
            // Get the last tracking number
            string? lastTrackingNumber = _context.Parcels
                .OrderByDescending(p => p.ParcelId) // safest: order by PK
                .Select(p => p.TrackingNumber)
                .FirstOrDefault();

            int nextNumber = 100010; // default start if no parcels

            if (!string.IsNullOrEmpty(lastTrackingNumber))
            {
                // Remove "TRK" prefix and parse the numeric part
                if (int.TryParse(lastTrackingNumber.Substring(3), out int lastNum))
                {
                    nextNumber = lastNum + 1;
                }
            }

            // Assign new tracking number
            parcel.TrackingNumber = "TRK" + nextNumber.ToString();


            _context.Parcels.Add(parcel);
            _context.SaveChanges();

            TempData["Success"] = $"Parcel successfully created! Tracking Number: {parcel.TrackingNumber}";
            return RedirectToAction("MyParcels");
        }

        // 🟩 View Customer Parcels
        public IActionResult MyParcels()
        {
            var customerId = HttpContext.Session.GetInt32("CustomerId");
            if (customerId == null)
                return RedirectToAction("Login", "Account");

            var parcels = _context.Parcels
                .Where(p => p.CustomerId == customerId)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();

            return View(parcels);
        }

        // 🟩 View parcel details + status updates
        [HttpGet]
        public IActionResult TrackParcel(int id)
        {
            // Check if customer is logged in
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Customer")
                return RedirectToAction("Login", "Account");

            // Get parcel and related updates
            var parcel = _context.Parcels.FirstOrDefault(p => p.ParcelId == id);
            if (parcel == null)
                return NotFound();

            var updates = _context.ParcelStatusUpdates
                .Where(u => u.ParcelId == id)
                .OrderByDescending(u => u.UpdatedAt)
                .ToList();

            ViewBag.Updates = updates;
            return View(parcel);  // This will load TrackParcel.cshtml
        }

        public IActionResult Index()
        {
            return RedirectToAction("MyParcels");
        }

    }
}

