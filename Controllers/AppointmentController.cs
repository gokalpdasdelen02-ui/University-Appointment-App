using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RandevuSistemi.Web.Data;
using RandevuSistemi.Web.Models;
using RandevuSistemi.Web.Helpers; // 📧 1. EKLEME: Mail Helper kütüphanesi

namespace RandevuSistemi.Web.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppointmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ==========================================
        // 1. RANDEVU ARAMA (ÖĞRENCİ İÇİN)
        // ==========================================
        [Authorize(Roles = "Ogrenci")]
        public async Task<IActionResult> Index()
        {
            // Sadece boş ve gelecekteki randevuları getir
            var appointments = await _context.Appointments
                .Include(a => a.Academician)
                .Where(x => x.IsAvailable && x.Tarih > DateTime.Now)
                .OrderBy(x => x.Tarih)
                .ToListAsync();

            return View(appointments);
        }

        // ==========================================
        // 2. RANDEVU ALMA (ONAY SAYFASI - GET) 🆕
        // ==========================================
        [HttpGet] // Linke tıklayınca burası çalışır
        [Authorize(Roles = "Ogrenci")]
        public async Task<IActionResult> Join(int? id)
        {
            if (id == null) return NotFound();

            var appointment = await _context.Appointments
                .Include(a => a.Academician)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (appointment == null) return NotFound();

            // Eğer randevu dolusuysa hata ver
            if (!appointment.IsAvailable)
            {
                TempData["Hata"] = "Bu randevu maalesef az önce başkası tarafından alındı. 😔";
                return RedirectToAction("Index");
            }

            return View(appointment); // Join.cshtml sayfasını açar
        }

        // ==========================================
        // 3. RANDEVU ALMA (İŞLEMİ YAP - POST) 💾
        // ==========================================
        [HttpPost, ActionName("Join")] // Form gönderilince burası çalışır
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Ogrenci")]
        public IActionResult JoinConfirmed(int id)
        {
            var userIdStr = User.FindFirst("UserId")?.Value;
            if (userIdStr == null) return RedirectToAction("Login", "Account");
            int ogrenciId = int.Parse(userIdStr);

            var appointment = _context.Appointments
                .Include(a => a.Academician)
                .FirstOrDefault(x => x.Id == id);

            if (appointment != null && appointment.IsAvailable)
            {
                // 1. Randevuyu Kaydet
                appointment.IsAvailable = false;
                appointment.StudentId = ogrenciId;
                _context.SaveChanges();

                // 2. Mail Gönder (Mevcut kodun aynısı)
                try
                {
                    var ogrenci = _context.Students.Find(ogrenciId);
                    if (ogrenci != null)
                    {
                        string mesaj = $@"
                            <h3>📅 Yeni Randevu Bildirimi</h3>
                            <p>Sayın <b>{appointment.Academician.Unvan} {appointment.Academician.Ad}</b>,</p>
                            <p><b>{ogrenci.Ad} {ogrenci.Soyad}</b> isimli öğrenci, 
                               <b>{appointment.Tarih.ToString("dd.MM.yyyy HH:mm")}</b> tarihi için randevu aldı.</p>
                            <br>
                            <p><i>Randevu Sistemi Otomatik Bildirimidir.</i></p>";

                        EmailHelper.Gonder(appointment.Academician.Email, "Yeni Randevu Alındı 📌", mesaj);
                    }
                }
                catch { }

                TempData["Basari"] = "Randevu başarıyla alındı! ✅";
                return RedirectToAction("MyAppointments");
            }

            ViewBag.Hata = "Bu randevu başkası tarafından alınmış olabilir!";
            return RedirectToAction("Index");
        }

        // ==========================================
        // 3. RANDEVULARIM (ÖĞRENCİ)
        // ==========================================
        [Authorize(Roles = "Ogrenci")]
        public IActionResult MyAppointments()
        {
            var userIdStr = User.FindFirst("UserId")?.Value;
            if (userIdStr == null) return RedirectToAction("Login", "Account");
            int ogrenciId = int.Parse(userIdStr);

            var myApps = _context.Appointments
                .Include(a => a.Academician)
                .Where(x => x.StudentId == ogrenciId)
                .OrderByDescending(x => x.Tarih)
                .ToList();

            return View(myApps);
        }

        // ==========================================
        // 4. RANDEVU İPTAL ETME (ÖĞRENCİ)
        // ==========================================
        [Authorize(Roles = "Ogrenci")]
        public IActionResult Cancel(int id)
        {
            var userIdStr = User.FindFirst("UserId")?.Value;
            if (userIdStr == null) return RedirectToAction("Login", "Account");
            int ogrenciId = int.Parse(userIdStr);

            var appointment = _context.Appointments
                .Include(a => a.Academician)
                .FirstOrDefault(x => x.Id == id && x.StudentId == ogrenciId);

            if (appointment != null)
            {
                // İptal edilen öğrenci ve hoca bilgilerini hafızaya al (Mail için)
                var hocaEmail = appointment.Academician.Email;
                var randevuTarihi = appointment.Tarih;
                var ogrenciAdi = User.Identity.Name;

                // Randevuyu Boşa Çıkar
                appointment.IsAvailable = true;
                appointment.StudentId = null;
                _context.SaveChanges();

                // 📧 3. İPTAL MAİLİ GÖNDER (BONUS EKLEME)
                try
                {
                    string mesaj = $@"
                        <h3>❌ Randevu İptali</h3>
                        <p><b>{ogrenciAdi}</b> isimli öğrenci, 
                           <b>{randevuTarihi.ToString("dd.MM.yyyy HH:mm")}</b> tarihindeki randevusunu iptal etti.</p>
                        <p>Bu saat şu an tekrar diğer öğrencilere açılmıştır.</p>";

                    EmailHelper.Gonder(hocaEmail, "Randevu İptal Edildi ⚠️", mesaj);
                }
                catch { }

                TempData["Basari"] = "Randevu iptal edildi.";
            }
            return RedirectToAction("MyAppointments");
        }

        // ==========================================
        // 5. PROGRAMIM (AKADEMİSYEN)
        // ==========================================
        [Authorize(Roles = "Akademisyen")]
        public IActionResult MySchedule()
        {
            var userIdStr = User.FindFirst("UserId")?.Value;
            if (userIdStr == null) return RedirectToAction("Login", "Account");
            int hocaId = int.Parse(userIdStr);

            var appointments = _context.Appointments
                .Include(x => x.Student)
                .Where(x => x.AcademicianId == hocaId)
                .OrderBy(x => x.Tarih)
                .ToList();

            return View(appointments);
        }

        // ==========================================
        // 6. YENİ SAAT EKLEME SAYFASI (AKADEMİSYEN)
        // ==========================================
        [Authorize(Roles = "Akademisyen")]
        public IActionResult Create()
        {
            return View();
        }

        // ==========================================
        // 7. TOPLU RANDEVU OLUŞTURMA (POST)
        // ==========================================
        [HttpPost]
        [Authorize(Roles = "Akademisyen")]
        public IActionResult Create(DateTime tarih, TimeSpan baslangicSaat, TimeSpan bitisSaat, int sure)
        {
            var userIdString = User.FindFirst("UserId")?.Value;

            if (userIdString != null)
            {
                int hocaId = int.Parse(userIdString);

                // 1. Temel Kontroller
                if (tarih.Date < DateTime.Now.Date)
                {
                    ViewBag.Hata = "Geçmiş bir tarihe randevu açamazsınız! ⏳";
                    return View();
                }

                if (baslangicSaat >= bitisSaat)
                {
                    ViewBag.Hata = "Başlangıç saati, bitiş saatinden önce olmalıdır! ⚠️";
                    return View();
                }

                // 2. DÖNGÜ ALGORİTMASI 🔄
                int eklenenSayisi = 0;
                int cakisanSayisi = 0;

                TimeSpan suankiSaat = baslangicSaat;

                while (suankiSaat < bitisSaat)
                {
                    DateTime randevuZamani = tarih.Date + suankiSaat;

                    // Çakışma Kontrolü
                    bool cakismaVarMi = _context.Appointments
                        .Any(x => x.AcademicianId == hocaId && x.Tarih == randevuZamani);

                    if (!cakismaVarMi)
                    {
                        var randevu = new Appointment
                        {
                            Tarih = randevuZamani,
                            IsAvailable = true,
                            AcademicianId = hocaId
                        };
                        _context.Appointments.Add(randevu);
                        eklenenSayisi++;
                    }
                    else
                    {
                        cakisanSayisi++;
                    }

                    suankiSaat = suankiSaat.Add(TimeSpan.FromMinutes(sure));
                }

                _context.SaveChanges();

                if (eklenenSayisi > 0)
                {
                    TempData["Basari"] = $"{eklenenSayisi} adet randevu başarıyla oluşturuldu! ✅" +
                                         (cakisanSayisi > 0 ? $" ({cakisanSayisi} tanesi dolu olduğu için atlandı)" : "");
                    return RedirectToAction("MySchedule");
                }
                else
                {
                    ViewBag.Hata = "Hiçbir randevu oluşturulamadı. Seçilen saatler dolu olabilir veya süre aralığı çok geniş.";
                    return View();
                }
            }

            return View();
        }

        // ==========================================
        // 8. RANDEVU SİLME (AKADEMİSYEN)
        // ==========================================
        [Authorize(Roles = "Akademisyen")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var appointment = await _context.Appointments.FindAsync(id);
            if (appointment != null)
            {
                _context.Appointments.Remove(appointment);
                await _context.SaveChangesAsync();
                TempData["Basari"] = "Randevu saati silindi. ✅";
            }

            return RedirectToAction(nameof(MySchedule));
        }

        // ==========================================
        // 📅 TAKVİM GÖRÜNÜMÜ İÇİN SAYFA
        // ==========================================
        public IActionResult Calendar()
        {
            return View();
        }

        // ==========================================
        // 📡 TAKVİME VERİ GÖNDEREN JSON SERVİSİ
        // ==========================================
        public IActionResult GetCalendarEvents()
        {
            var appointments = _context.Appointments
                .Include(a => a.Academician)
                .ToList();

            var filteredAppointments = appointments
                .Where(x => !x.IsAvailable || (x.IsAvailable && x.Tarih > DateTime.Now))
                .ToList();

            var events = filteredAppointments.Select(x => new
            {
                id = x.Id,
                title = (x.IsAvailable ? "Boş: " : "Dolu: ") + x.Academician.Unvan + " " + x.Academician.Ad,
                start = x.Tarih.ToString("yyyy-MM-ddTHH:mm:ss"),
                backgroundColor = x.IsAvailable ? "#28a745" : "#dc3545",
                borderColor = x.IsAvailable ? "#28a745" : "#dc3545",
                url = x.IsAvailable ? "/Appointment/Join/" + x.Id : ""
            });

            return Json(events);
        }
    }
}