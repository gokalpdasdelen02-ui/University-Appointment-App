using Microsoft.AspNetCore.Mvc;
using RandevuSistemi.Web.Data;
using RandevuSistemi.Web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using RandevuSistemi.Web.Helpers;

namespace RandevuSistemi.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Login()
        {
            if (User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Admin")) return RedirectToAction("Index", "Admin"); // Admin Paneli
                if (User.IsInRole("Akademisyen")) return RedirectToAction("MySchedule", "Appointment");
                if (User.IsInRole("Ogrenci")) return RedirectToAction("Index", "Appointment");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string email, string sifre)
        {
            // Şifreyi hashleyerek kontrol et
            string sifreHash = Hasher.Do(sifre);

            // 1. Admin Kontrolü
            var admin = _context.Admins.FirstOrDefault(x => x.Email == email && x.Sifre == sifreHash);
            if (admin != null)
            {
                await GirisYap(admin.Id, admin.AdSoyad, "Admin", null);
                // Eskiden: return RedirectToAction("Index", "Admin");
                return RedirectToAction("Index", "Home"); // 🏠 YENİ: Ana Sayfaya Git
            }

            // 2. Akademisyen Kontrolü
            var hoca = _context.Academicians.FirstOrDefault(x => x.Email == email && x.Sifre == sifreHash);
            if (hoca != null)
            {
                await GirisYap(hoca.Id, hoca.Unvan + " " + hoca.Ad, "Akademisyen", hoca.ProfilResmi);
                // Eskiden: return RedirectToAction("MySchedule", "Appointment");
                return RedirectToAction("Index", "Home"); // 🏠 YENİ: Ana Sayfaya Git
            }

            // 3. Öğrenci Kontrolü
            var ogrenci = _context.Students.FirstOrDefault(x => x.Email == email && x.Sifre == sifreHash);
            if (ogrenci != null)
            {
                await GirisYap(ogrenci.Id, ogrenci.Ad + " " + ogrenci.Soyad, "Ogrenci", ogrenci.ProfilResmi);
                // Eskiden: return RedirectToAction("Index", "Appointment");
                return RedirectToAction("Index", "Home"); // 🏠 YENİ: Ana Sayfaya Git
            }

            ViewBag.Hata = "Hatalı E-Posta veya Şifre!";
            return View();
        }

        // 🛠️ GÜNCELLENEN GİRİŞ METODU (Resim Parametresi Eklendi)
        private async Task GirisYap(int userId, string userName, string role, string? resimAdi)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, userName),
                new Claim(ClaimTypes.Role, role),
                new Claim("UserId", userId.ToString()),
                // Resim yoksa boş kalsın, varsa adını yazsın
                new Claim("ProfilResmi", resimAdi ?? "")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties { IsPersistent = true };

            // Eski oturumu silip yenisini açıyoruz (Cookie Update)
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        public IActionResult Profile()
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return RedirectToAction("Login");

            int userId = int.Parse(userIdClaim);
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            if (role == "Akademisyen")
            {
                var hoca = _context.Academicians.Find(userId);
                if (hoca == null) return RedirectToAction("Logout");
                return View(hoca);
            }
            else
            {
                var ogrenci = _context.Students.Find(userId);
                if (ogrenci == null) return RedirectToAction("Logout");
                return View(ogrenci);
            }
        }

        [HttpPost]
        public async Task<IActionResult> ProfileUpdate(string ad, string soyad, string unvan, string email, string sifre, IFormFile? profilResmi)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (userIdClaim == null) return RedirectToAction("Login");

            int userId = int.Parse(userIdClaim);
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            // 🔒 1. ŞİFREYİ HASHLE (GÜVENLİK)
            // Kullanıcının formdan gönderdiği şifreyi okunamaz hale getiriyoruz.
            string yeniSifreHash = Hasher.Do(sifre);

            string? guncelResimAdi = null;
            string guncelIsim = "";     // Cookie'yi güncellemek için
            string? mevcutResim = null; // Cookie'yi güncellemek için

            // 📸 2. RESİM KAYDETME İŞLEMİ
            if (profilResmi != null)
            {
                var uzanti = Path.GetExtension(profilResmi.FileName);
                guncelResimAdi = $"p_{userId}_{Guid.NewGuid()}{uzanti}";
                var klasorYolu = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/profiles");
                if (!Directory.Exists(klasorYolu)) Directory.CreateDirectory(klasorYolu);

                using (var stream = new FileStream(Path.Combine(klasorYolu, guncelResimAdi), FileMode.Create))
                {
                    await profilResmi.CopyToAsync(stream);
                }
            }

            // 3. VERİTABANI GÜNCELLEME
            if (role == "Akademisyen")
            {
                var hoca = _context.Academicians.Find(userId);
                if (hoca != null)
                {
                    hoca.Ad = ad;
                    hoca.Unvan = unvan;
                    hoca.Email = email;

                    // 🔒 Şifreli halini kaydediyoruz
                    hoca.Sifre = yeniSifreHash;

                    if (guncelResimAdi != null) hoca.ProfilResmi = guncelResimAdi;

                    _context.SaveChanges();

                    // Cookie için güncel verileri hazırla
                    guncelIsim = hoca.Unvan + " " + hoca.Ad;
                    mevcutResim = hoca.ProfilResmi;
                }
                ViewBag.Mesaj = "Bilgileriniz başarıyla güncellendi! ✅";

                // 🔄 Çerezleri Yenile (İsim veya Resim değişmiş olabilir)
                await GirisYap(userId, guncelIsim, role, mevcutResim);

                return View("Profile", hoca);
            }
            else // Öğrenciyse
            {
                var ogrenci = _context.Students.Find(userId);
                if (ogrenci != null)
                {
                    ogrenci.Ad = ad;
                    ogrenci.Soyad = soyad;
                    ogrenci.Email = email;

                    // 🔒 Şifreli halini kaydediyoruz
                    ogrenci.Sifre = yeniSifreHash;

                    if (guncelResimAdi != null) ogrenci.ProfilResmi = guncelResimAdi;

                    _context.SaveChanges();

                    // Cookie için güncel verileri hazırla
                    guncelIsim = ogrenci.Ad + " " + ogrenci.Soyad;
                    mevcutResim = ogrenci.ProfilResmi;
                }
                ViewBag.Mesaj = "Bilgileriniz başarıyla güncellendi! ✅";

                // 🔄 Çerezleri Yenile
                await GirisYap(userId, guncelIsim, role, mevcutResim);

                return View("Profile", ogrenci);
            }
        }
    }
}