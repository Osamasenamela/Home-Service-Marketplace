using System.Diagnostics;
using Home_Service_Marketplace.Models;
using Home_Service_Marketplace.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Home_Service_Marketplace.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var categories = await _context.Categories
                .Where(c => c.IsActive)
                .Take(6)
                .ToListAsync();

            var featuredServiceProviders = await _context.ServiceProviders
                .Include(sp => sp.User)
                .Where(sp => sp.IsActive && sp.IsVerified)
                .OrderByDescending(sp => sp.Rating)
                .Take(4)
                .ToListAsync();

            ViewBag.Categories = categories;
            ViewBag.FeaturedServiceProviders = featuredServiceProviders;

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
