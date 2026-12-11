using magaza.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace magaza.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class MesajlarController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MesajlarController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Gelen mesajları yeniden eskiye listeler
        public async Task<IActionResult> Index()
        {
            var mesajlar = await _context.Iletisims
                .OrderByDescending(x => x.Tarih)
                .ToListAsync();

            return View(mesajlar);
        }

        // Mesajı siler
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var mesaj = await _context.Iletisims.FindAsync(id);
            if (mesaj != null)
            {
                _context.Iletisims.Remove(mesaj);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Mesaj silindi.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}