using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RandevuSistemi.Web.Models;
using RandevuSistemi.Web.Data; // Bunu eklemeyi unutma

namespace RandevuSistemi.Web.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context; // Veritabanı bağlantısı

    // Constructor güncellendi
    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    // ==============================================================
    // 🛠️ BU METOD SİSTEME GARANTİ ÇALIŞAN KULLANICI EKLER
    // ==============================================================
    public IActionResult SistemKurulum()
    {
        // 1. Önce Test Hocası Var mı Bakalım? Yoksa Ekleyelim.
        if (!_context.Academicians.Any(x => x.Email == "hoca@test.com"))
        {
            _context.Academicians.Add(new Academician
            {
                Ad = "Test",

                Unvan = "Prof. Dr.",
                Bolum = "Bilgisayar Müh.",
                Email = "hoca@test.com",
                Sifre = "123" // Şifre: 123
            });
        }

        // 2. Test Öğrencisi Var mı Bakalım? Yoksa Ekleyelim.
        if (!_context.Students.Any(x => x.Email == "ogrenci@test.com"))
        {
            _context.Students.Add(new Student
            {
                Ad = "Test",
                Soyad = "Ogrenci",
                Bolum = "Yazılım Müh.",

                Email = "ogrenci@test.com",
                Sifre = "123" // Şifre: 123
            });
        }

        _context.SaveChanges();

        return Content("✅ KURULUM TAMAMLANDI!\n\n" +
                       "Aşağıdaki bilgilerle giriş yapabilirsin:\n\n" +
                       "👨‍🏫 HOCA: hoca@test.com  /  Şifre: 123\n" +
                       "👨‍🎓 ÖĞRENCİ: ogrenci@test.com  /  Şifre: 123\n\n" +
                       "Şimdi tarayıcıdan Geri dönüp giriş yapmayı dene.");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}