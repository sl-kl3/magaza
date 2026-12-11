using magaza.Data;
using magaza.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using X.PagedList.Extensions;

namespace magaza.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize]
    [Authorize]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private void KategorileriYukle(int? seciliId = null)
        {
            ViewBag.CategoryList = new SelectList(
                _context.Categories.OrderBy(c => c.Name).ToList(),
                "Id",
                "Name",
                seciliId
            );
        }

        // Ürün listesi (sayfalı)
        public IActionResult Index(int page = 1)
        {
            int pageSize = 5;
            var products = _context.Products
                .Include(p => p.Category)
                .OrderByDescending(p => p.Id)
                .ToPagedList(page, pageSize);

            return View(products);
        }

        // Ürün ekleme sayfası
        [HttpGet]
        public IActionResult Create()
        {
            KategorileriYukle();
            return View();
        }

        // Ürün ekleme işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Product product, IFormFile? ImageFile)
        {
            ModelState.Remove("Category");
            ModelState.Remove("ImageUrl");

            if (!ModelState.IsValid)
            {
                KategorileriYukle(product.CategoryId);
                return View(product);
            }

            if (ImageFile != null && ImageFile.Length > 0)
            {
                string uzanti = Path.GetExtension(ImageFile.FileName).ToLower();
                string[] izinliUzantilar = { ".jpg", ".jpeg", ".png", ".webp", ".bmp" };

                if (izinliUzantilar.Contains(uzanti))
                {
                    string yeniResimAdi = Guid.NewGuid().ToString() + uzanti;
                    string yuklemeKlasoru = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");

                    if (!Directory.Exists(yuklemeKlasoru))
                    {
                        Directory.CreateDirectory(yuklemeKlasoru);
                    }

                    string tamYol = Path.Combine(yuklemeKlasoru, yeniResimAdi);
                    using (var stream = new FileStream(tamYol, FileMode.Create))
                    {
                        await ImageFile.CopyToAsync(stream);
                    }

                    product.ImageUrl = "/images/products/" + yeniResimAdi;
                }
            }

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Ürün başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        // Ürün güncelleme sayfası
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            KategorileriYukle(product.CategoryId);
            return View(product);
        }

        // Ürün güncelleme işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Product product, IFormFile? ImageFile)
        {
            ModelState.Remove("Category");
            ModelState.Remove("ImageUrl");

            if (!ModelState.IsValid)
            {
                KategorileriYukle(product.CategoryId);
                return View(product);
            }

            var mevcutUrun = await _context.Products.FindAsync(product.Id);
            if (mevcutUrun == null)
                return NotFound();

            mevcutUrun.Name = product.Name;
            mevcutUrun.Price = product.Price;
            mevcutUrun.Stock = product.Stock;
            mevcutUrun.Description = product.Description;
            mevcutUrun.CategoryId = product.CategoryId;

            // Yeni görsel seçildiyse eskisini silip yenisini kaydet
            if (ImageFile != null && ImageFile.Length > 0)
            {
                string uzanti = Path.GetExtension(ImageFile.FileName).ToLower();
                string[] izinliUzantilar = { ".jpg", ".jpeg", ".png", ".webp", ".bmp" };

                if (izinliUzantilar.Contains(uzanti))
                {
                    if (!string.IsNullOrEmpty(mevcutUrun.ImageUrl))
                    {
                        string eskiYol = Path.Combine(
                            Directory.GetCurrentDirectory(),
                            "wwwroot",
                            mevcutUrun.ImageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)
                        );
                        if (System.IO.File.Exists(eskiYol))
                        {
                            System.IO.File.Delete(eskiYol);
                        }
                    }

                    string yeniResimAdi = Guid.NewGuid().ToString() + uzanti;
                    string yuklemeKlasoru = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "products");

                    if (!Directory.Exists(yuklemeKlasoru))
                    {
                        Directory.CreateDirectory(yuklemeKlasoru);
                    }

                    string tamYol = Path.Combine(yuklemeKlasoru, yeniResimAdi);
                    using (var stream = new FileStream(tamYol, FileMode.Create))
                    {
                        await ImageFile.CopyToAsync(stream);
                    }

                    mevcutUrun.ImageUrl = "/images/products/" + yeniResimAdi;
                }
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Ürün güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // Ürün silme işlemi
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            if (!string.IsNullOrEmpty(product.ImageUrl))
            {
                string dosyaYolu = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    product.ImageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)
                );
                if (System.IO.File.Exists(dosyaYolu))
                {
                    System.IO.File.Delete(dosyaYolu);
                }
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Ürün silindi.";
            return RedirectToAction(nameof(Index));
        }
    }
}