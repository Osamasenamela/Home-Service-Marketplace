using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Home_Service_Marketplace.Data;
using Home_Service_Marketplace.Models;

namespace Home_Service_Marketplace.Controllers
{
    [Authorize]
    public class JobController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public JobController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var jobs = await _context.Jobs
                .Include(j => j.Customer)
                .Include(j => j.ServiceProvider)
                .Include(j => j.Service)
                .Where(j => j.CustomerId == user.Id)
                .OrderByDescending(j => j.CreatedAt)
                .ToListAsync();

            return View(jobs);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _context.Categories
                .Where(c => c.IsActive)
                .ToListAsync();
            ViewBag.Categories = categories;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Job model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                model.CustomerId = user.Id;
                model.CreatedAt = DateTime.UtcNow;
                model.Status = "Pending";

                _context.Jobs.Add(model);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index");
            }

            var categories = await _context.Categories
                .Where(c => c.IsActive)
                .ToListAsync();
            ViewBag.Categories = categories;
            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var job = await _context.Jobs
                .Include(j => j.Customer)
                .Include(j => j.ServiceProvider)
                .Include(j => j.Service)
                .Include(j => j.Reviews)
                .FirstOrDefaultAsync(j => j.Id == id);

            if (job == null)
            {
                return NotFound();
            }

            return View(job);
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int id)
        {
            var job = await _context.Jobs.FindAsync(id);
            if (job == null)
            {
                return NotFound();
            }

            job.Status = "Cancelled";
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Review(int id)
        {
            var job = await _context.Jobs
                .Include(j => j.ServiceProvider)
                .FirstOrDefaultAsync(j => j.Id == id);

            if (job == null || job.Status != "Completed")
            {
                return NotFound();
            }

            return View(new Review { JobId = id });
        }

        [HttpPost]
        public async Task<IActionResult> Review(Review model)
        {
            if (ModelState.IsValid)
            {
                var job = await _context.Jobs
                    .Include(j => j.ServiceProvider)
                    .FirstOrDefaultAsync(j => j.Id == model.JobId);

                if (job == null)
                {
                    return NotFound();
                }

                var user = await _userManager.GetUserAsync(User);
                model.CustomerId = user.Id;
                model.ServiceProviderId = job.ServiceProviderId?.ToString();
                model.CreatedAt = DateTime.UtcNow;

                _context.Reviews.Add(model);
                await _context.SaveChangesAsync();

                // Update service provider rating
                if (job.ServiceProviderId.HasValue)
                {
                    await UpdateServiceProviderRating(job.ServiceProviderId.Value);
                }

                return RedirectToAction("Details", new { id = model.JobId });
            }

            return View(model);
        }

        private async Task UpdateServiceProviderRating(int serviceProviderId)
        {
            var serviceProvider = await _context.ServiceProviders.FindAsync(serviceProviderId);
            if (serviceProvider != null)
            {
                var reviews = await _context.Reviews
                    .Where(r => r.ServiceProviderId == serviceProviderId.ToString())
                    .ToListAsync();

                if (reviews.Any())
                {
                    serviceProvider.Rating = (decimal)reviews.Average(r => r.Rating);
                    serviceProvider.TotalJobs = reviews.Count;
                    await _context.SaveChangesAsync();
                }
            }
        }
    }
}
