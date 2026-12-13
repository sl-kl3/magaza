using magaza.Data;
using magaza.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Veritabaný baðlantýsý
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Cookie tabanlý giriþ ayarlarý
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/GirisYap";
        options.AccessDeniedPath = "/Login/GirisYap";
    });

builder.Services.AddControllersWithViews();
// Sepet için session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    // Veritabaný ve tablolar yoksa kendisi oluþturur
    db.Database.Migrate();

    var hasher = new PasswordHasher<Admin>();

    if (!db.Admins.Any())
    {
        // Ýlk admin: kullanýcý adý admin, þifre 1234 (hash'lenmiþ saklanýr)
        var admin = new Admin { KullaniciAdi = "admin", onay = true };
        admin.Sifre = hasher.HashPassword(admin, "1234");
        db.Admins.Add(admin);
        db.SaveChanges();
    }
    else
    {
        // Eskiden düz metin kaydedilmiþ þifreleri hash'e çevirir
        var eskiler = db.Admins
            .Where(a => a.Sifre != null && !a.Sifre.StartsWith("AQAAAA"))
            .ToList();
        foreach (var a in eskiler)
        {
            a.Sifre = hasher.HashPassword(a, a.Sifre!);
        }
        db.SaveChanges();
    }

    // 10 tek kelimelik kategori ve birebir fotoðraflý 50 ürün
    if (!db.Categories.Any() && !db.Products.Any())
    {
        var kElektronik = new Category { Name = "Elektronik" };
        var kOyun = new Category { Name = "Oyun" };
        var kSes = new Category { Name = "Ses" };
        var kGiyim = new Category { Name = "Giyim" };
        var kAyakkabi = new Category { Name = "Ayakkabý" };
        var kCanta = new Category { Name = "Çanta" };
        var kAksesuar = new Category { Name = "Aksesuar" };
        var kSanat = new Category { Name = "Sanat" };
        var kSeramik = new Category { Name = "Seramik" };
        var kYasam = new Category { Name = "Yaþam" };

        db.Categories.AddRange(kElektronik, kOyun, kSes, kGiyim, kAyakkabi, kCanta, kAksesuar, kSanat, kSeramik, kYasam);
        db.SaveChanges();

        db.Products.AddRange(
            // 1. Elektronik
            new Product { Name = "Laptop Pro X1", Description = "Ýnce alüminyum gövde, yüksek hýz ve uzun pil ömrü.", Price = 38999, Stock = 8, CategoryId = kElektronik.Id, ImageUrl = "/images/products/urun-1.jpg" },
            new Product { Name = "MacBook Pro Dizüstü", Description = "Yüksek renk doðruluklu ekranýyla tasarým ve yazýlým bilgisayarý.", Price = 49999, Stock = 5, CategoryId = kElektronik.Id, ImageUrl = "/images/products/urun-2.jpg" },
            new Product { Name = "Studio Dizüstü Bilgisayar", Description = "Güçlü iþlemcisi ve sessiz soðutmasýyla çalýþma bilgisayarý.", Price = 44999, Stock = 6, CategoryId = kElektronik.Id, ImageUrl = "/images/products/urun-3.jpg" },
            new Product { Name = "Tablet Pro", Description = "Kalem destekli geniþ ekranýyla dijital çizim ve not alma tableti.", Price = 18499, Stock = 12, CategoryId = kElektronik.Id, ImageUrl = "/images/products/urun-4.jpg" },
            new Product { Name = "DSLR Fotoðraf Makinesi", Description = "Deðiþtirilebilir lensli profesyonel fotoðraf ve video kamerasý.", Price = 24500, Stock = 6, CategoryId = kElektronik.Id, ImageUrl = "/images/products/urun-5.jpg" },

            // 2. Oyun
            new Product { Name = "RGB Mekanik Oyuncu Klavyesi", Description = "Hýzlý tepkili mekanik switch ve özelleþtirilebilir RGB ýþýk.", Price = 2399, Stock = 19, CategoryId = kOyun.Id, ImageUrl = "/images/products/urun-6.jpg" },
            new Product { Name = "Kompakt Kablosuz Klavye", Description = "Minimalist %65 tasarým ve çoklu cihaz destekli mekanik klavye.", Price = 1899, Stock = 18, CategoryId = kOyun.Id, ImageUrl = "/images/products/urun-7.jpg" },
            new Product { Name = "Kablosuz Gaming Mouse", Description = "Ultra hafif gövde ve 26.000 DPI hassas optik sensör.", Price = 1599, Stock = 26, CategoryId = kOyun.Id, ImageUrl = "/images/products/urun-8.jpg" },
            new Product { Name = "4K Gaming Monitör", Description = "27 inç IPS panel, 144Hz yenileme hýzý ve HDR desteði.", Price = 13999, Stock = 7, CategoryId = kOyun.Id, ImageUrl = "/images/products/urun-9.jpg" },
            new Product { Name = "Nintendo Switch OLED", Description = "7 inç canlý OLED ekranlý taþýnabilir ve TV uyumlu konsol.", Price = 14499, Stock = 9, CategoryId = kOyun.Id, ImageUrl = "/images/products/urun-10.jpg" },
            new Product { Name = "PlayStation 5 Dijital", Description = "Ultra hýzlý SSD ve yeni nesil DualSense kol ile oyun deneyimi.", Price = 23900, Stock = 6, CategoryId = kOyun.Id, ImageUrl = "/images/products/urun-11.jpg" },

            // 3. Ses
            new Product { Name = "ANC Kablosuz Kulaklýk", Description = "Aktif gürültü engelleme ve 40 saat kesintisiz pil ömrü.", Price = 3499, Stock = 20, CategoryId = kSes.Id, ImageUrl = "/images/products/urun-12.jpg" },
            new Product { Name = "Stüdyo Bluetooth Kulaklýk", Description = "Dengeli ses profili ve yumuþak kulak yastýklarý.", Price = 2799, Stock = 15, CategoryId = kSes.Id, ImageUrl = "/images/products/urun-13.jpg" },
            new Product { Name = "Taþýnabilir Bluetooth Hoparlör", Description = "Güçlü bas performansý ve suya dayanýklý kompakt gövde.", Price = 1799, Stock = 24, CategoryId = kSes.Id, ImageUrl = "/images/products/urun-14.jpg" },
            new Product { Name = "Elektro Gitar Özel Seri", Description = "Sahne ve stüdyo kayýtlarý için sýcak tonlara sahip elektro gitar.", Price = 14999, Stock = 4, CategoryId = kSes.Id, ImageUrl = "/images/products/urun-15.jpg" },

            // 4. Giyim
            new Product { Name = "Oversize Unisex Hoodie", Description = "Kalýn pamuklu þardonlu kumaþ ve rahat kesim kapüþonlu.", Price = 1199, Stock = 32, CategoryId = kGiyim.Id, ImageUrl = "/images/products/urun-16.jpg" },
            new Product { Name = "Siyah Deri Ceket", Description = "Klasik kesim, rüzgar geçirmeyen þýk biker ceket.", Price = 3299, Stock = 10, CategoryId = kGiyim.Id, ImageUrl = "/images/products/urun-17.jpg" },
            new Product { Name = "Vintage Kot Ceket", Description = "Yýkamalý denim kumaþtan zamansýz sokak ceketi.", Price = 1899, Stock = 15, CategoryId = kGiyim.Id, ImageUrl = "/images/products/urun-18.jpg" },
            new Product { Name = "Organik Beyaz Tiþört", Description = "%100 organik pamuktan nefes alan temel tiþört.", Price = 499, Stock = 45, CategoryId = kGiyim.Id, ImageUrl = "/images/products/urun-19.jpg" },
            new Product { Name = "Kýrmýzý Sokak Tiþörtü", Description = "Canlý renk ve rahat kalýp günlük pamuklu tiþört.", Price = 549, Stock = 35, CategoryId = kGiyim.Id, ImageUrl = "/images/products/urun-20.jpg" },
            new Product { Name = "Yazlýk Kot Þort", Description = "Rahat kesimli, sýcak havalar için ideal denim þort.", Price = 799, Stock = 22, CategoryId = kGiyim.Id, ImageUrl = "/images/products/urun-21.jpg" },

            // 5. Ayakkabý
            new Product { Name = "Kýrmýzý Koþu Sneaker", Description = "Yastýklamalý tabanýyla hem spor hem sokak stiline uygun sneaker.", Price = 2899, Stock = 17, CategoryId = kAyakkabi.Id, ImageUrl = "/images/products/urun-22.jpg" },
            new Product { Name = "Günlük Spor Sneaker", Description = "Hafif file yüzeyli, esnek tabanlý yürüyüþ ve koþu ayakkabýsý.", Price = 2499, Stock = 21, CategoryId = kAyakkabi.Id, ImageUrl = "/images/products/urun-23.jpg" },
            new Product { Name = "Klasik Deri Ayakkabý", Description = "El iþçiliði dikiþli, özel günler ve ofis için þýk deri ayakkabý.", Price = 3299, Stock = 11, CategoryId = kAyakkabi.Id, ImageUrl = "/images/products/urun-24.jpg" },
            new Product { Name = "Rahat Ev Terliði", Description = "Yumuþak tabanlý ve nefes alan dokulu günlük ev terliði.", Price = 449, Stock = 30, CategoryId = kAyakkabi.Id, ImageUrl = "/images/products/urun-25.jpg" },

            // 6. Çanta
            new Product { Name = "Laptop Sýrt Çantasý", Description = "16 inç laptop bölmeli, su itici kumaþtan günlük sýrt çantasý.", Price = 1499, Stock = 22, CategoryId = kCanta.Id, ImageUrl = "/images/products/urun-26.jpg" },
            new Product { Name = "Seyahat Sýrt Çantasý", Description = "Geniþ iç hacimli, dayanýklý doða ve seyahat sýrt çantasý.", Price = 2199, Stock = 12, CategoryId = kCanta.Id, ImageUrl = "/images/products/urun-27.jpg" },
            new Product { Name = "Kanvas Sýrt Çantasý", Description = "Okul ve þehir hayatý için hafif ve ergonomik kanvas çanta.", Price = 1149, Stock = 20, CategoryId = kCanta.Id, ImageUrl = "/images/products/urun-28.jpg" },
            new Product { Name = "Deri Sýrt Çantasý", Description = "Klasik tasarýmlý, dayanýklý ve þýk günlük deri sýrt çantasý.", Price = 2399, Stock = 9, CategoryId = kCanta.Id, ImageUrl = "/images/products/urun-29.jpg" },
            new Product { Name = "Minimalist El Çantasý", Description = "Günlük kombinler için zarif tasarýmlý kadýn el çantasý.", Price = 1699, Stock = 15, CategoryId = kCanta.Id, ImageUrl = "/images/products/urun-30.jpg" },

            // 7. Aksesuar
            new Product { Name = "AMOLED Akýllý Saat", Description = "Kalp ritmi, spor takibi ve bildirim özellikli akýllý saat.", Price = 4299, Stock = 19, CategoryId = kAksesuar.Id, ImageUrl = "/images/products/urun-31.jpg" },
            new Product { Name = "Minimalist Kol Saati", Description = "Safir camlý ve ince kadranlý modern analog saat.", Price = 2699, Stock = 13, CategoryId = kAksesuar.Id, ImageUrl = "/images/products/urun-32.jpg" },
            new Product { Name = "Çelik Kol Saati", Description = "Paslanmaz çelik kordonlu suya dayanýklý klasik saat.", Price = 3199, Stock = 11, CategoryId = kAksesuar.Id, ImageUrl = "/images/products/urun-33.jpg" },
            new Product { Name = "Retro Güneþ Gözlüðü", Description = "UV400 korumalý polarize camlý güneþ gözlüðü.", Price = 899, Stock = 26, CategoryId = kAksesuar.Id, ImageUrl = "/images/products/urun-34.jpg" },
            new Product { Name = "Ýnci Kolye", Description = "18 ayar altýn kaplama þýk ve zarif zincir kolye.", Price = 1299, Stock = 16, CategoryId = kAksesuar.Id, ImageUrl = "/images/products/urun-35.jpg" },
            new Product { Name = "Klasik Fötr Þapka", Description = "Yün karýþýmlý keçe dokulu zamansýz stil þapka.", Price = 649, Stock = 18, CategoryId = kAksesuar.Id, ImageUrl = "/images/products/urun-36.jpg" },

            // 8. Sanat
            new Product { Name = "Sulu Boya Paleti ve Fýrça Seti", Description = "Canlý renk tonlarý ve ince uçlu fýrçasýyla sulu boya seti.", Price = 740, Stock = 20, CategoryId = kSanat.Id, ImageUrl = "/images/products/urun-37.jpg" },
            new Product { Name = "Sanatçý Boya Kutusu ve Fýrçalar", Description = "Profesyonel tüp boyalar, palet ve fýrçalardan oluþan atölye seti.", Price = 1490, Stock = 12, CategoryId = kSanat.Id, ImageUrl = "/images/products/urun-38.jpg" },
            new Product { Name = "Mavi Kýrmýzý Soyut Tablo", Description = "Modern ekspresyonist tarzda yüksek çözünürlüklü kanvas tablo.", Price = 950, Stock = 14, CategoryId = kSanat.Id, ImageUrl = "/images/products/urun-39.jpg" },
            new Product { Name = "Kýrmýzý Mavi Soyut Kanvas", Description = "Canlý renk geçiþleriyle öne çýkan dekoratif duvar sanatý.", Price = 990, Stock = 10, CategoryId = kSanat.Id, ImageUrl = "/images/products/urun-40.jpg" },
            new Product { Name = "Altýn ve Kahve Soyut Tablo", Description = "Sýcak tonlarda dokulu modern sanat baskýsý.", Price = 890, Stock = 16, CategoryId = kSanat.Id, ImageUrl = "/images/products/urun-41.jpg" },
            new Product { Name = "Siyah Beyaz Soyut Tablo", Description = "Minimalist mekanlar için kontrast aðýrlýklý modern tablo.", Price = 850, Stock = 15, CategoryId = kSanat.Id, ImageUrl = "/images/products/urun-42.jpg" },
            new Product { Name = "Mor Turuncu Modern Poster", Description = "Renkli kolaj ve soyut sanat sevenler için özel baský.", Price = 690, Stock = 18, CategoryId = kSanat.Id, ImageUrl = "/images/products/urun-43.jpg" },

            // 9. Seramik
            new Product { Name = "El Yapýmý Beyaz Seramik Vazo", Description = "Mat beyaz sýr kaplamalý, atölyede elde þekillendirilmiþ vazo.", Price = 699, Stock = 16, CategoryId = kSeramik.Id, ImageUrl = "/images/products/urun-44.jpg" },
            new Product { Name = "Seramik Tasarým Kupa", Description = "El iþçiliði sýr kaplamalý sýcak içecek kupasý.", Price = 299, Stock = 38, CategoryId = kSeramik.Id, ImageUrl = "/images/products/urun-45.jpg" },
            new Product { Name = "Stoneware Kahve Kupasý", Description = "350 ml hacimli doðal dokulu dayanýklý kahve kupasý.", Price = 349, Stock = 30, CategoryId = kSeramik.Id, ImageUrl = "/images/products/urun-46.jpg" },

            // 10. Yaþam
            new Product { Name = "Masaüstü Sukulent", Description = "Çalýþma masalarý için bakýmý kolay canlý dekoratif bitki.", Price = 299, Stock = 40, CategoryId = kYasam.Id, ImageUrl = "/images/products/urun-47.jpg" },
            new Product { Name = "Modern Masa Lambasý", Description = "Göz yormayan sýcak ýþýklý minimalist çalýþma lambasý.", Price = 1299, Stock = 18, CategoryId = kYasam.Id, ImageUrl = "/images/products/urun-48.jpg" },
            new Product { Name = "Yeþil Kadife Koltuk", Description = "Yumuþak dokulu kadife kumaþlý þýk üçlü salon koltuðu.", Price = 18900, Stock = 3, CategoryId = kYasam.Id, ImageUrl = "/images/products/urun-49.jpg" },
            new Product { Name = "Modern Tekli Berjer Koltuk", Description = "Ergonomik oturumlu, ahþap ayaklý modern tekli koltuk.", Price = 7490, Stock = 5, CategoryId = kYasam.Id, ImageUrl = "/images/products/urun-50.jpg" }
        );
        db.SaveChanges();

    }

    // Hakkýmýzda için örnek yazý
    if (!db.Hakkimizdas.Any())
    {
        db.Hakkimizdas.Add(new Hakkimizda
        {
            Aciklama = "<p>Maðazamýza Hoþ Geldiniz. Kaliteli ürünleri uygun fiyatlarla sizlerle buluþturuyoruz.</p>"
        });
        db.SaveChanges();
    }
}

if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();