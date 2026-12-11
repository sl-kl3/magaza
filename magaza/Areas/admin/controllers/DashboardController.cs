using Microsoft.AspNetCore.Authorization;
using magaza.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace magaza.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [Authorize]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TotalCategories = await _context.Categories.CountAsync();
            ViewBag.TotalProducts = await _context.Products.CountAsync();
            ViewBag.TotalStock = await _context.Products.SumAsync(p => (int?)p.Stock) ?? 0;
            ViewBag.LowStockCount = await _context.Products.CountAsync(p => p.Stock <= 5);

            var recentProducts = await _context.Products
                .Include(p => p.Category)
                .OrderByDescending(p => p.Id)
                .Take(5)
                .ToListAsync();

            return View(recentProducts);
        }
    }
}