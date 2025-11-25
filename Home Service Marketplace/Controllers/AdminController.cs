using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Home_Service_Marketplace.Data;
using Home_Service_Marketplace.Models;

namespace Home_Service_Marketplace.Controllers
{
    [Authorize]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var stats = new
            {
                TotalUsers = await _context.Users.CountAsync(),
                TotalServiceProviders = await _context.ServiceProviders.CountAsync(),
                TotalJobs = await _context.Jobs.CountAsync(),
                PendingJobs = await _context.Jobs.CountAsync(j => j.Status == "Pending"),
                CompletedJobs = await _context.Jobs.CountAsync(j => j.Status == "Completed"),
                TotalRevenue = await _context.Jobs
                    .Where(j => j.Status == "Completed")
                    .SumAsync(j => j.PlatformCommission)
            };

            var recentJobs = await _context.Jobs
                .Include(j => j.Customer)
                .Include(j => j.ServiceProvider)
                .OrderByDescending(j => j.CreatedAt)
                .Take(10)
                .ToListAsync();

            var pendingProviders = await _context.ServiceProviders
                .Include(sp => sp.User)
                .Where(sp => !sp.IsVerified)
                .ToListAsync();

            ViewBag.Stats = stats;
            ViewBag.RecentJobs = recentJobs;
            ViewBag.PendingProviders = pendingProviders;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> VerifyProvider(int id)
        {
            var provider = await _context.ServiceProviders.FindAsync(id);
            if (provider != null)
            {
                provider.IsVerified = true;
                provider.VerifiedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> RejectProvider(int id)
        {
            var provider = await _context.ServiceProviders.FindAsync(id);
            if (provider != null)
            {
                provider.IsActive = false;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}
