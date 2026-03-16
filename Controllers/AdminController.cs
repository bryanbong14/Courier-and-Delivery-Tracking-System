using CourierTrackingSystem.Models;
using CourierTrackingSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using BCrypt.Net;
using QuestPDF.Infrastructure;
using System.Globalization;
using System.Linq;
using System;
using System.Collections.Generic;

namespace CourierTrackingSystem.Controllers
{
    public class AdminController : Controller
    {
        private readonly CourierTrackingDbContext _context;

        public AdminController(CourierTrackingDbContext context)
        {
            _context = context;


        }

        [HttpGet]
        public IActionResult GenerateReport()
        {
            var totalParcels = _context.Parcels.Count();
            var delivered = _context.Parcels.Count(p => p.CurrentStatus == "Delivered");
            var inTransit = _context.Parcels.Count(p => p.CurrentStatus == "In Transit");
            var outForDelivery = _context.Parcels.Count(p => p.CurrentStatus == "Out for Delivery"); // NEW
            var pending = _context.Parcels.Count(p => p.CurrentStatus == "Pending Pickup");

            ViewBag.TotalParcels = totalParcels;
            ViewBag.Delivered = delivered;
            ViewBag.InTransit = inTransit;
            ViewBag.OutForDelivery = outForDelivery; // NEW
            ViewBag.Pending = pending;

            return View();
        }



        public IActionResult Index()
        {
            // Dashboard summary stats
            ViewBag.TotalParcels = _context.Parcels.Count();
            ViewBag.TotalStaff = _context.Staff.Count();
            ViewBag.PendingParcels = _context.Parcels.Count(p => p.CurrentStatus == "Pending Pickup");

            // Load recent updates (include related parcel for tracking number)
            var latestUpdates = _context.ParcelStatusUpdates
                .Include(u => u.Parcel) // ✅ Include Parcel to access TrackingNumber
                .OrderByDescending(u => u.UpdatedAt)
                .Take(10)
                .ToList();

            return View(latestUpdates);
        }

        // 🟩 Generate PDF Report
        public IActionResult GenerateReportPdf()
        {
            var reportData = _context.Parcels
                .GroupBy(p => p.CurrentStatus)
                .Select(g => new ParcelReportViewModel
                {
                    Status = g.Key ?? "Unknown",
                    Count = g.Count()
                })
                .ToList();

            try
            {
                var pdfBytes = CreateParcelReportPdf(reportData);
                return File(pdfBytes, "application/pdf", "ParcelReport.pdf");
            }
            catch (Exception ex)
            {
                // In development, show details; in production, log and show friendly message.
#if DEBUG
                return Content($"PDF generation failed: {ex.Message}\n\n{ex.StackTrace}");
#else
        // TODO: log the exception to a file or telemetry here
        return StatusCode(500, "Unable to generate PDF report at this time.");
#endif
            }
        }

        private byte[] CreateParcelReportPdf(List<ParcelReportViewModel> reportData)
        {
            reportData ??= new List<ParcelReportViewModel>();
            int total = reportData.Sum(r => r.Count);
            float maxBarWidth = 400f; // max bar width in points

            // Define colors for each status
            var statusColors = new Dictionary<string, Color>
    {
        { "Pending Pickup", Colors.Orange.Medium },
        { "In Transit", Colors.Blue.Medium },
        { "Out for Delivery", Colors.Purple.Medium },
        { "Delivered", Colors.Green.Medium },
        { "Unknown", Colors.Grey.Medium }
    };

            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(40);
                    page.DefaultTextStyle(x => x.FontSize(11).FontFamily("Helvetica"));

                    // ================= HEADER =================
                    page.Header()
                        .AlignCenter()
                        .Text("📦 Courier Tracking System")
                        .SemiBold().FontSize(18).FontColor(Colors.Blue.Medium);

                    // ================= CONTENT =================
                    page.Content().PaddingVertical(15).Column(column =>
                    {
                        column.Spacing(15);

                        // Report title
                        column.Item().Text("Parcel Status Summary Report")
                            .Bold().FontSize(14).FontColor(Colors.Black);

                        // Generated date
                        column.Item().Text($"Generated on: {DateTime.Now:dddd, MMMM d, yyyy hh:mm tt}")
                            .FontSize(10).FontColor(Colors.Grey.Darken1);

                        // Bar chart for each status
                        column.Item().Column(chartCol =>
                        {
                            foreach (var row in reportData)
                            {
                                // Calculate safe percent
                                double rawPercent = total > 0 ? (double)row.Count / total * 100 : 0;
                                double percent = Math.Clamp(rawPercent, 0, 100);

                                // Safe key for dictionary
                                var statusKey = row.Status ?? "Unknown";
                                var color = statusColors.ContainsKey(statusKey) ? statusColors[statusKey] : Colors.Grey.Medium;

                                chartCol.Item().Column(barCol =>
                                {
                                    barCol.Spacing(2);

                                    // Status label + count
                                    barCol.Item().Row(r =>
                                    {
                                        r.RelativeItem(2).Text(statusKey).FontSize(11);
                                        r.RelativeItem(1).AlignRight().Text($"{row.Count} ({percent:0.0}%)").FontSize(11);
                                    });

                                    // Colored bar
                                    barCol.Item().Height(16).Background(Colors.Grey.Lighten3).Element(bg =>
                                    {
                                        bg.Width((float)(percent / 100.0 * maxBarWidth))
                                          .Height(16)
                                          .Background(color);
                                    });
                                });
                            }

                            // Total parcels
                            chartCol.Item().PaddingTop(10)
                                .Text($"Total Parcels: {total}")
                                .Bold().FontColor(Colors.Blue.Darken3);
                        });

                        // Signature line
                        column.Item().PaddingTop(25).AlignRight()
                            .Text("_________________________\nAdministrator Signature")
                            .FontSize(10).FontColor(Colors.Grey.Darken2);

                        // Footer note
                        column.Item().PaddingTop(10)
                            .Text($"This report summarizes parcel statuses recorded in the Courier Tracking System as of {DateTime.Now:MMMM yyyy}.")
                            .Italic().FontColor(Colors.Grey.Darken1);
                    });

                    // ================= FOOTER =================
                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.Span("Generated automatically by Courier Tracking System • ");
                        x.Span($"Page {x.CurrentPageNumber} of {x.TotalPages}")
                            .FontSize(9).FontColor(Colors.Grey.Darken1);
                    });
                });
            });

            return doc.GeneratePdf();
        }







        public IActionResult ManageStaff()
        {
            // Assuming you store logged-in admin's StaffId in session
            int? currentAdminId = HttpContext.Session.GetInt32("StaffId");

            var staff = _context.Staff.ToList();
            ViewBag.CurrentAdminId = currentAdminId;

            return View(staff);
        }

        [HttpGet]
        public IActionResult AddStaff()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddStaff(Staff staff, string plainPassword)
        {
            // 1️⃣ Check required fields
            if (string.IsNullOrWhiteSpace(staff.FullName) || string.IsNullOrWhiteSpace(staff.Email))
            {
                TempData["Warning"] = "⚠️ Full Name and Email are required.";
                return View(staff);
            }

            if (string.IsNullOrWhiteSpace(plainPassword))
            {
                TempData["Warning"] = "⚠️ Password is required.";
                return View(staff);
            }

            // 2️⃣ Check duplicate email
            if (_context.Staff.Any(s => s.Email == staff.Email))
            {
                TempData["Warning"] = $"⚠️ The email '{staff.Email}' is already registered.";
                return View(staff);
            }

            // 3️⃣ Hash the password before saving
            staff.PasswordHash = BCrypt.Net.BCrypt.HashPassword(plainPassword);

            // 4️⃣ Set default values
            staff.IsActive = true;
            staff.CreatedAt = DateTime.Now;

            try
            {
                _context.Staff.Add(staff);
                _context.SaveChanges();
                TempData["Success"] = $"Staff '{staff.FullName}' added successfully!";
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error saving staff: " + ex.Message);
                return View(staff);
            }

            return RedirectToAction("ManageStaff");
        }





        [HttpGet]
        public IActionResult EditStaff(int id)
        {
            var staff = _context.Staff.Find(id);
            if (staff == null)
                return NotFound();

            return View(staff);
        }

        [HttpPost]
        public IActionResult EditStaff(int StaffId, string FullName, string Email, int RoleId, bool IsActive, string newPassword)
        {
            var staff = _context.Staff.Find(StaffId);
            if (staff == null)
                return NotFound();

            // Check for duplicate email (excluding current staff)
            if (_context.Staff.Any(s => s.Email == Email && s.StaffId != StaffId))
            {
                ModelState.AddModelError("Email", "⚠️ This email is already registered to another staff.");
                return View(staff);
            }

            staff.FullName = FullName;
            staff.Email = Email;
            staff.RoleId = RoleId;
            staff.IsActive = IsActive;

            if (!string.IsNullOrEmpty(newPassword))
            {
                staff.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            }

            _context.SaveChanges();

            TempData["Success"] = "Staff updated successfully!";
            return RedirectToAction("ManageStaff");
        }



        public IActionResult DeleteStaff(int id)
        {
            var staff = _context.Staff.Find(id);

            if (staff == null)
            {
                return NotFound();   // or RedirectToAction("ManageStaff");
            }

            _context.Staff.Remove(staff);
            _context.SaveChanges();

            return RedirectToAction("ManageStaff");
        }

        // -----------------------------
        // CUSTOMER MANAGEMENT
        // -----------------------------
        public IActionResult ManageCustomers()
        {
            var customers = _context.Customers.ToList();
            return View(customers);
        }

        public IActionResult DeleteCustomer(int id)
        {
            var customer = _context.Customers.Find(id);

            if (customer == null)
            {
                return NotFound();   // or RedirectToAction("ManageCustomers");
            }

            _context.Customers.Remove(customer);
            _context.SaveChanges();

            return RedirectToAction("ManageCustomers");
        }
    }
}
