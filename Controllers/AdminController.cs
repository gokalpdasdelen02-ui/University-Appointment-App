using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RandevuSistemi.Web.Data;

namespace RandevuSistemi.Web.Controllers
{
    [Authorize(Roles = "Admin")] // Sadece Admin girebilir!
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // İstatistikleri Hesapla
            ViewBag.OgrenciSayisi = _context.Students.Count();
            ViewBag.HocaSayisi = _context.Academicians.Count();
            ViewBag.RandevuSayisi = _context.Appointments.Count();

            // 📊 GRAFİK İÇİN YENİ VERİLER
            // Dolu randevu: StudentId'si olanlar (dolu)
            int doluRandevular = _context.Appointments.Count(x => !x.IsAvailable);

            // Boş randevu: IsAvailable = true olanlar
            int bosRandevular = _context.Appointments.Count(x => x.IsAvailable);

            ViewBag.DoluRandevu = doluRandevular;
            ViewBag.BosRandevu = bosRandevular;

            return View();
        }
    }
}