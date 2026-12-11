using magaza.Data;
using magaza.Models;
using Microsoft.AspNetCore.Mvc;

namespace magaza.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const string CartKey = "Cart";

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Session'daki sepeti okur, yoksa boş liste verir
        private List<CartItem> GetCart()
        {
            return HttpContext.Session.GetObject<List<CartItem>>(CartKey) ?? new List<CartItem>();
        }

        private void SaveCart(List<CartItem> cart)
        {
            HttpContext.Session.SetObject(CartKey, cart);
        }

        // Sepetim sayfası
        public IActionResult Index()
        {
            return View(GetCart());
        }

        // Sepete ürün ekler
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int id, int quantity = 1)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                return NotFound();

            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.ProductId == id);
            int mevcutAdet = item?.Quantity ?? 0;

            if (quantity < 1)
                quantity = 1;

            if (mevcutAdet + quantity > product.Stock)
            {
                TempData["Hata"] = $"'{product.Name}' için stokta yeterli ürün yok (stok: {product.Stock}).";
                return RedirectToAction(nameof(Index));
            }

            if (item == null)
            {
                cart.Add(new CartItem
                {
                    ProductId = product.Id,
                    Name = product.Name,
                    Price = product.Price,
                    ImageUrl = product.ImageUrl,
                    Quantity = quantity
                });
            }
            else
            {
                item.Quantity += quantity;
            }

            SaveCart(cart);
            TempData["Basari"] = $"'{product.Name}' sepete eklendi.";
            return RedirectToAction(nameof(Index));
        }

        // Adedi günceller
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int id, int quantity)
        {
            var cart = GetCart();
            var item = cart.FirstOrDefault(x => x.ProductId == id);

            if (item != null)
            {
                if (quantity < 1)
                {
                    cart.Remove(item);
                }
                else
                {
                    var product = await _context.Products.FindAsync(id);
                    if (product != null && quantity > product.Stock)
                    {
                        TempData["Hata"] = $"'{product.Name}' için en fazla {product.Stock} adet seçebilirsin.";
                        quantity = product.Stock;
                    }
                    item.Quantity = quantity;
                }
                SaveCart(cart);
            }

            return RedirectToAction(nameof(Index));
        }

        // Tek ürünü sepetten çıkarır
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Remove(int id)
        {
            var cart = GetCart();
            cart.RemoveAll(x => x.ProductId == id);
            SaveCart(cart);
            return RedirectToAction(nameof(Index));
        }

        // Sepeti tamamen boşaltır
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Clear()
        {
            SaveCart(new List<CartItem>());
            return RedirectToAction(nameof(Index));
        }
    }
}