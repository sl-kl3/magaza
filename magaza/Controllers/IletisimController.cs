using magaza.Data;
using magaza.Models;
using Microsoft.AspNetCore.Mvc;

namespace magaza.Controllers
{
    public class IletisimController : Controller
    {
        private readonly ApplicationDbContext _context;

        public IletisimController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Sayfayı açar
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        // Formdan gelen mesajı kaydeder
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Iletisim model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            model.Tarih = DateTime.Now;
            _context.Iletisims.Add(model);
            await _context.SaveChangesAsync();

            TempData["Basari"] = "Mesajınız alındı, teşekkür ederiz.";
            return RedirectToAction(nameof(Index));
        }
    }
}