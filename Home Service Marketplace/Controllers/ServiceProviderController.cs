using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Home_Service_Marketplace.Data;
using Home_Service_Marketplace.Models;

namespace Home_Service_Marketplace.Controllers
{
    [Authorize]
    public class ServiceProviderController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _userManager;

        public ServiceProviderController(ApplicationDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var serviceProviders = await _context.ServiceProviders
                .Include(sp => sp.User)
                .Include(sp => sp.Categories)
                .ThenInclude(c => c.Category)
                .Where(sp => sp.IsActive)
                .ToListAsync();

            return View(serviceProviders);
        }

        public async Task<IActionResult> Details(int id)
        {
            var serviceProvider = await _context.ServiceProviders
                .Include(sp => sp.User)
                .Include(sp => sp.Services)
                .Include(sp => sp.Categories)
                .ThenInclude(c => c.Category)
                .FirstOrDefaultAsync(sp => sp.Id == id);

            if (serviceProvider == null)
            {
                return NotFound();
            }

            return View(serviceProvider);
        }

        [HttpGet]
        public IActionResult Register()
        {
            var categories = _context.Categories.Where(c => c.IsActive).ToList();
            ViewBag.Categories = categories;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(Models.ServiceProvider model, List<int> selectedCategories)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                model.UserId = user.Id;
                model.CreatedAt = DateTime.UtcNow;

                _context.ServiceProviders.Add(model);
                await _context.SaveChangesAsync();

                // Add selected categories
                if (selectedCategories != null && selectedCategories.Any())
                {
                    foreach (var categoryId in selectedCategories)
                    {
                        _context.ServiceProviderCategories.Add(new ServiceProviderCategory
                        {
                            ServiceProviderId = model.Id,
                            CategoryId = categoryId,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction("Index");
            }

            var categories = _context.Categories.Where(c => c.IsActive).ToList();
            ViewBag.Categories = categories;
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var serviceProvider = await _context.ServiceProviders
                .Include(sp => sp.Categories)
                .FirstOrDefaultAsync(sp => sp.Id == id);

            if (serviceProvider == null)
            {
                return NotFound();
            }

            var categories = _context.Categories.Where(c => c.IsActive).ToList();
            ViewBag.Categories = categories;
            return View(serviceProvider);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Models.ServiceProvider model, List<int> selectedCategories)
        {
            if (ModelState.IsValid)
            {
                var serviceProvider = await _context.ServiceProviders.FindAsync(model.Id);
                if (serviceProvider == null)
                {
                    return NotFound();
                }

                serviceProvider.BusinessName = model.BusinessName;
                serviceProvider.Description = model.Description;
                serviceProvider.LicenseNumber = model.LicenseNumber;
                serviceProvider.InsuranceNumber = model.InsuranceNumber;
                serviceProvider.ServiceAreas = model.ServiceAreas;
                serviceProvider.HourlyRate = model.HourlyRate;
                serviceProvider.CalloutFee = model.CalloutFee;

                // Update categories
                var existingCategories = _context.ServiceProviderCategories
                    .Where(spc => spc.ServiceProviderId == model.Id);
                _context.ServiceProviderCategories.RemoveRange(existingCategories);

                if (selectedCategories != null && selectedCategories.Any())
                {
                    foreach (var categoryId in selectedCategories)
                    {
                        _context.ServiceProviderCategories.Add(new ServiceProviderCategory
                        {
                            ServiceProviderId = model.Id,
                            CategoryId = categoryId,
                            CreatedAt = DateTime.UtcNow
                        });
                    }
                }

                await _context.SaveChangesAsync();
                return RedirectToAction("Details", new { id = model.Id });
            }

            var categories = _context.Categories.Where(c => c.IsActive).ToList();
            ViewBag.Categories = categories;
            return View(model);
        }
    }
}
