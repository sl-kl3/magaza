using magaza.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace magaza.Controllers
{
    public class HakkimizdaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HakkimizdaController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var hakkimizda = await _context.Hakkimizdas.FirstOrDefaultAsync();
            return View(hakkimizda);
        }
    }
}