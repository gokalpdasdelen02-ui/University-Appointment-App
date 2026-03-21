using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RandevuSistemi.Web.Data;
using RandevuSistemi.Web.Models;
using RandevuSistemi.Web.Helpers;

namespace RandevuSistemi.Web.Controllers
{
    // Giriş yapan herkes bu Controller'a erişebilir (Liste için)
    [Authorize]
    public class AcademicianController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AcademicianController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. HOCA LİSTESİ (HERKES GÖREBİLİR)
        // ==========================================
        public async Task<IActionResult> Index()
        {
            return View(await _context.Academicians.ToListAsync());
        }

        // ==========================================
        // 2. DETAY GÖRÜNTÜLEME
        // ==========================================
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var academician = await _context.Academicians.FirstOrDefaultAsync(m => m.Id == id);
            if (academician == null) return NotFound();

            return View(academician);
        }

        // ==========================================
        // 🛑 YÖNETİM İŞLEMLERİ (SADECE ADMIN) 🛑
        // ==========================================

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            // Bölüm listesini hazırlayıp sayfaya (View) gönderiyoruz
            ViewBag.Bolumler = new List<string>
            {
                "Bilgisayar Mühendisliği",
                "Elektrik-Elektronik Mühendisliği",
                "Endüstri Mühendisliği",
                "Makine Mühendisliği",
                "Mimarlık",
                "İnşaat Mühendisliği",
                "Tıp Fakültesi",
                "Hukuk Fakültesi"
            };
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,Ad,Unvan,Bolum,Email,Sifre")] Academician academician)
        {
            if (ModelState.IsValid)
            {
                // Şifreyi hashle
                academician.Sifre = Hasher.Do(academician.Sifre);

                _context.Add(academician);
                await _context.SaveChangesAsync();
                TempData["Basari"] = "Yeni hoca başarıyla eklendi! ✅";
                return RedirectToAction(nameof(Index));
            }
            return View(academician);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var academician = await _context.Academicians.FindAsync(id);
            if (academician == null) return NotFound();

            // Bölüm listesini düzenleme sayfasına da gönderiyoruz
            ViewBag.Bolumler = new List<string>
            {
                "Bilgisayar Mühendisliği",
                "Elektrik-Elektronik Mühendisliği",
                "Endüstri Mühendisliği",
                "Makine Mühendisliği",
                "Mimarlık",
                "İnşaat Mühendisliği",
                "Tıp Fakültesi",
                "Hukuk Fakültesi"
            };

            return View(academician);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Ad,Unvan,Bolum,Email,Sifre,ProfilResmi")] Academician academician)
        {
            if (id != academician.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Şifreyi hashle (Admin düzenlerken şifreyi tekrar girmelidir)
                    academician.Sifre = Hasher.Do(academician.Sifre);

                    _context.Update(academician);
                    await _context.SaveChangesAsync();
                    TempData["Basari"] = "Hoca bilgileri güncellendi! ✅";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AcademicianExists(academician.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(academician);
        }

        // ==========================================
        // 🗑️ SİLME İŞLEMİ (FOREIGN KEY DÜZELTMESİ)
        // ==========================================

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var academician = await _context.Academicians.FindAsync(id);

            if (academician != null)
            {
                // 🛠️ KRİTİK ADIM: Hoca silinmeden önce randevularını sil!
                // Çünkü hoca yoksa, o randevuların bir sahibi olamaz.
                var randevular = _context.Appointments.Where(a => a.AcademicianId == id).ToList();

                if (randevular.Any())
                {
                    _context.Appointments.RemoveRange(randevular); // Toplu silme
                }

                // Şimdi hocayı silebiliriz
                _context.Academicians.Remove(academician);
                await _context.SaveChangesAsync();

                TempData["Basari"] = "Akademisyen ve tüm randevuları silindi. 🗑️";
            }
            else
            {
                TempData["Hata"] = "Silinecek kayıt bulunamadı.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool AcademicianExists(int id)
        {
            return _context.Academicians.Any(e => e.Id == id);
        }
    }
}