using System.Security.Claims;
using magaza.Data;
using magaza.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace magaza.Controllers
{
    public class LoginController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoginController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Giriş sayfasını açar
        [AllowAnonymous]
        public IActionResult GirisYap()
        {
            return View();
        }

        // Giriş işlemi
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GirisYap(Admin model)
        {
            var admin = await _context.Admins
                .SingleOrDefaultAsync(x => x.KullaniciAdi == model.KullaniciAdi && x.onay == true);

            if (admin != null)
            {
                var hasher = new PasswordHasher<Admin>();
                var sonuc = hasher.VerifyHashedPassword(admin, admin.Sifre!, model.Sifre ?? "");

                if (sonuc != PasswordVerificationResult.Failed)
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, admin.KullaniciAdi!)
                    };

                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                    return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                }
            }

            ViewBag.Uyari = "Kullanıcı adı ve/veya şifre yanlış";
            return View(model);
        }

        // Çıkış işlemi
        public async Task<IActionResult> Cikis()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}