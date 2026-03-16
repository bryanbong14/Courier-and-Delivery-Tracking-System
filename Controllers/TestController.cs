using Microsoft.AspNetCore.Mvc;
using CourierTrackingSystem.Models;

namespace CourierTrackingSystem.Controllers
{
    public class TestController : Controller
    {
        private readonly CourierTrackingDbContext _context;
        public TestController(CourierTrackingDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var count = _context.Parcels.Count();
            return Content($"Database connection successful! Parcels in DB: {count}");
        }
    }
}
