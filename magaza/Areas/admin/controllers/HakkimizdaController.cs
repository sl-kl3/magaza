using magaza.Data;
using magaza.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace magaza.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class HakkimizdaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HakkimizdaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Düzenleme sayfasını açar
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var hakkimizda = await _context.Hakkimizdas.FirstOrDefaultAsync()
                             ?? new Hakkimizda();
            return View(hakkimizda);
        }

        // Yazıyı kaydeder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Hakkimizda model)
        {
            var hakkimizda = await _context.Hakkimizdas.FirstOrDefaultAsync();

            if (hakkimizda == null)
            {
                _context.Hakkimizdas.Add(new Hakkimizda { Aciklama = model.Aciklama });
            }
            else
            {
                hakkimizda.Aciklama = model.Aciklama;
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Hakkımızda yazısı güncellendi.";
            return RedirectToAction(nameof(Index));
        }
    }
}