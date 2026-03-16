using CourierTrackingSystem.Models;
using CourierTrackingSystem.Services;
using CourierTrackingSystem.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace CourierTrackingSystem.Controllers
{
    public class StaffController : Controller
    {
        private readonly CourierTrackingDbContext _context;
        private readonly EmailService _emailService;

        public StaffController(CourierTrackingDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        // 🟩 List all parcels
        public IActionResult Index(string? search, string? statusFilter)
        {
            var parcels = _context.Parcels.AsQueryable();

            // Search by tracking number, sender, or receiver name (handle nulls)
            if (!string.IsNullOrEmpty(search))
            {
                parcels = parcels.Where(p =>
                    (p.TrackingNumber ?? "").Contains(search) ||
                    (p.SenderName ?? "").Contains(search) ||
                    (p.ReceiverName ?? "").Contains(search));
            }

            // Filter by parcel status, include "Delivered"
            if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "All")
            {
                parcels = parcels.Where(p => (p.CurrentStatus ?? "") == statusFilter);
            }

            var parcelList = parcels.OrderByDescending(p => p.CreatedAt).ToList();

            // Pass search/filter back to view for UI persistence
            ViewBag.SearchTerm = search;
            ViewBag.StatusFilter = statusFilter ?? "All";

            return View(parcelList);
        }


        // 🟩 Create new parcel (GET)
        [HttpGet]
        public IActionResult AddParcel()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Staff" && role != "Admin")
                return RedirectToAction("Login", "Account");

            return View(new SendParcelViewModel());
        }


        // 🟩 Create new parcel (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddParcel(SendParcelViewModel model)
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Staff" && role != "Admin")
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(model);

            var staffId = HttpContext.Session.GetInt32("StaffId");

            // Generate tracking number
            string? lastTrackingNumber = _context.Parcels
                .OrderByDescending(p => p.ParcelId)
                .Select(p => p.TrackingNumber)
                .FirstOrDefault();

            int nextNumber = 100010;

            if (!string.IsNullOrEmpty(lastTrackingNumber))
            {
                if (int.TryParse(lastTrackingNumber.Substring(3), out int lastNum))
                {
                    nextNumber = lastNum + 1;
                }
            }

            var parcel = new Parcel
            {
                TrackingNumber = "TRK" + nextNumber,
                CurrentStatus = "Pending Pickup",
                CreatedAt = DateTime.Now,
                CreatedByStaffId = staffId,

                SenderName = model.SenderName,
                SenderEmail = model.SenderEmail,
                SenderAddress = model.SenderAddress,

                ReceiverName = model.ReceiverName,
                ReceiverEmail = model.ReceiverEmail,
                ReceiverAddress = model.ReceiverAddress,
                ReceiverCity = model.ReceiverCity,
                ReceiverPhone = model.ReceiverPhone,

                Description = model.Description,
                Weight = (decimal?)model.Weight,
            };

            _context.Parcels.Add(parcel);
            _context.SaveChanges();

            TempData["Success"] = "Parcel added successfully! Tracking Number: " + parcel.TrackingNumber;
            return RedirectToAction("AddParcel");
        }


        // 🟩 Update parcel status (GET)
        [HttpGet]
        public IActionResult UpdateStatus(int id)
        {
            var parcel = _context.Parcels.FirstOrDefault(p => p.ParcelId == id);
            if (parcel == null)
                return NotFound();

            return View(parcel);
        }

        // Change the method signature to async and return Task<IActionResult>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string status, string location, string notes)
        {
            var parcel = _context.Parcels.FirstOrDefault(p => p.ParcelId == id);
            if (parcel == null)
                return NotFound();

            // ✅ Get logged-in staff ID from session
            var staffId = HttpContext.Session.GetInt32("StaffId");
            if (staffId == null)
            {
                TempData["Error"] = "Your session has expired. Please log in again.";
                return RedirectToAction("Login", "Account");
            }

            // ✅ Update parcel current status
            parcel.CurrentStatus = status;

            // ✅ Record status update with staff ID
            _context.ParcelStatusUpdates.Add(new ParcelStatusUpdate
            {
                ParcelId = id,
                Status = status,
                Location = location,
                Notes = notes ?? string.Empty,
                UpdatedAt = DateTime.Now,
                UpdatedByStaffId = staffId.Value  // 👈 this prevents null error
            });

            _context.SaveChanges();

            TempData["Success"] = $"Parcel {parcel.TrackingNumber} status updated to '{status}' successfully!";

            // ✅ Send notification when delivered
            if (status == "Delivered" && !string.IsNullOrEmpty(parcel.ReceiverEmail))
            {
                string subject = $"Delivery Confirmation – Parcel {parcel.TrackingNumber}";
                string trackingLink = $"https://localhost:7122/Home/TrackParcel?trackingNumber={parcel.TrackingNumber}";

                string body = $@"
                    <html>
                    <body style='font-family:Segoe UI, Arial, sans-serif; color:#333;'>
                        <div style='border:1px solid #ddd; padding:20px; border-radius:8px; max-width:600px; margin:auto;'>
                            <h2 style='color:#007bff;'>Parcel Tracking System</h2>
                            <p>Dear {parcel.ReceiverName},</p>

                            <p>Your parcel with tracking number <strong>{parcel.TrackingNumber}</strong> 
                            has been <strong>successfully delivered</strong>.</p>

                            <p>You can view the full delivery details here:</p>

                            <p>
                                <a href='{trackingLink}' 
                                   style='color:#007bff; font-size:16px; text-decoration:none;'>
                                   Click here to view your parcel status
                                </a>
                            </p>

                            <hr style='border:none; border-top:1px solid #eee;' />

                            <p style='font-size:13px; color:#777;'>
                                Best regards,<br />
                                <strong>Courier Tracking System Team</strong><br />
                            </p>
                        </div>
                    </body>
                    </html>";


                try
                {
                    await _emailService.SendEmailAsync(parcel.ReceiverEmail, subject, body);
                    Console.WriteLine($"✅ Email sent successfully to {parcel.ReceiverEmail}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Email failed: {ex.Message}");
                }
            }

            return RedirectToAction(nameof(Index));
        }

    }
}

